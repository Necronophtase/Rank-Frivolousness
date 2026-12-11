$\newcommand{\Lagr}{\mathcal{L}}$
$\newcommand{\dxi}{\dot{\xi}}$
$\newcommand{\ddxi}{\ddot{\xi}}$
$\newcommand{\pdv}[2]{\frac{\partial #1}{\partial #2}}$
$\newcommand{\pxy}{p_{x,y}}$

## Definition:
Take a continuous function $f:\mathbb{R}^n\to\mathbb{R}^+$. 
Let $\pxy $ for $x,y\in\mathbb{R}^n$ denote the set of once-differentiable functions $\xi:[0, 1]\to\mathbb{R}^n$ obeying $\xi(0) = x$ and $\xi(1)=y$.
Define a function $d:(\mathbb{R}^n)^2\to\mathbb{R}$ by $$d(x, y) = \text{inf}_{\xi\in \pxy }\int_\xi f(r)ds = \text{inf}_{\xi\in \pxy }\int_0^1 f(\xi(t))|\xi'(t)|dt$$
Is $d$ a metric on $\mathbb{R}^n$? 

Bonus points: Is that infemum always a minimum?

Metric axioms: 
- $d(x, y)\geq 0$
    - $f(x)>0$ by definition, and $|\xi(t)|\geq0$ by the absolute value bars. So the integrand $f(\xi(t))|\xi'(t)|$ is nonnegative, and the integral of a nonnegative function is nonnegative. Since the set we are taking infemum over is bounded below by 0, its greatest lower bound is at least 0.
- $d(x, y)=0 \iff x=y$
    - $(\to)$ Let $\neg (x=y)$. Then do a contrapositive proof based on the fact that it moves, 5head.
    - $(\gets)$ Consider $\xi\in p_{x,x}$ given by $\xi(t) = x$. Then $|\xi'(t)|=0$, so $d(x,x)\leq0$. But from first axiom $d(x,x)\geq0$, so $d(x,x)=0$.
- $d(x, y) = d(y, x)$
    - Note that every path $\xi(t)\in \pxy $ corresponds to exactly one path $\xi(1-t)\in p_{y,x}$. Note that these paths give the same integral result. Therefore the infemum integral result is the same.
- $d(x, z)+d(z, y)\leq d(x, y)$
    - Consider that $\exists\xi\in\pxy$ such that $\xi(0.5)=z$, and let $\zeta_1\in p_{x, z} := \zeta_1(t)=\xi(t/2)$ and $\zeta_2\in p_{z, y} := \zeta_2(t) = \xi(t/2+0.5)$ so 

$$\int_0^1 f(\zeta_1(t))|\zeta_1'(t)|dt + \int_0^1 f(\zeta_2(t))|\zeta_2'(t)|dt = \int_0^1 f(\xi(t))|\xi'(t)|dt$$

Then every $d(x, z)+d(z, y)$ reflects a path in $\pxy$, so the infemum of $\pxy$ is at most one of them.

## Minimization
Finding the specific $\xi$ for points $x, y$ is a question of minimizing the functional $\int_{\xi(t)}\Lagr(\xi, \dxi)dt$, which can be done with the Euler-Lagrange equation(s): $$\pdv{\Lagr}{\xi_i}=\frac{d}{dt}\pdv{\Lagr}{\dxi_i}$$
Our Lagrangian is $$f(\xi)|\dxi|=\Lagr(\xi,\dxi)=\Lagr(\xi_x,\xi_y,\xi_z,\dxi_x,\dxi_y,\dxi_z)=f(\xi_x,\xi_y,\xi_z)\sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}$$ 

It will have $\pdv{\Lagr}{\xi_i}$ dependent on $f$, but the $\frac{d}{dt}\pdv{\Lagr}{\dxi_i}$ will be the same for each $i$: 
$$\frac{d}{dt}\pdv{\Lagr}{\dxi_i}$$
$$\frac{d}{dt}\pdv{}{\dxi_i}f(\xi_x,\xi_y,\xi_z)(\dxi_x^2+\dxi_y^2+\dxi_z^2)^{1/2}$$
$$\frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\frac{1}{2}(\dxi_x^2+\dxi_y^2+\dxi_z^2)^{-1/2}(2\dxi_i)$$
$$\frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\dxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}$$
$$\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}+f(\xi_x,\xi_y,\xi_z)\left[\frac{d}{dt}\dxi_i\sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}\right]$$
$$\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}+f(\xi_x,\xi_y,\xi_z)\left[ \ddxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2} + \dxi_i \frac{d}{dt}\sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2} \right]$$
$$\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}+f(\xi_x,\xi_y,\xi_z)\left[ \ddxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2} + \dxi_i \left(-\frac{1}{2}(\dxi_x^2+\dxi_y^2+\dxi_z^2)^{-3/2}(2\dxi_x\ddxi_x+2\dxi_y\ddxi_y+2\dxi_z\ddxi_z)\right)\right]$$
$$\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}+f(\xi_x,\xi_y,\xi_z)\left[ \ddxi_i \sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2} - \dxi_i \left(\frac{(\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z)}{\sqrt{\dxi_x^2+\dxi_y^2+\dxi_z^2}^{3}}\right)\right]$$
$$\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i |\dxi|+f(\xi_x,\xi_y,\xi_z)\left[ \ddxi_i |\dxi| - \dxi_i \left(\frac{(\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z)}{|\dxi|^{3}}\right)\right]$$

Considering a test value of $f(\xi)=e^{\xi_x}$, we will have:
$$\frac{df}{dt} = e^{\xi_x}\dxi_x$$
$$\pdv{f}{\xi_x}=e^{\xi_x}$$
$$\pdv{f}{\xi_y}=\pdv{f}{\xi_z}=0$$
So for this $f$ we will have 
$$\frac{d}{dt}\pdv{\Lagr}{\dxi_i}=
\left[ \frac{d}{dt}f(\xi_x,\xi_y,\xi_z)\right] \dxi_i |\dxi|+f(\xi_x,\xi_y,\xi_z)\left[ \ddxi_i |\dxi| - \dxi_i \left(\frac{(\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z)}{|\dxi|^{3}}\right)\right]$$
$$=\left[ e^{\xi_x}\dxi_x\right] \dxi_i |\dxi|+e^{\xi_x}\left[ \ddxi_i |\dxi| - \dxi_i \left(\frac{(\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z)}{|\dxi|^{3}}\right)\right]$$
$$=e^{\xi_x}\dxi_x \dxi_i |\dxi|+e^{\xi_x}\ddxi_i |\dxi| - e^{\xi_x}\dxi_i \left(\frac{(\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z)}{|\dxi|^{3}}\right)$$
$$=e^{\xi_x}\left[\dxi_x \dxi_i |\dxi|+\ddxi_i |\dxi| - \dxi_i \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{3}}\right)\right]$$
So the Euler-Lagrange equations are:
$\begin{equation}
e^{\xi_x} =e^{\xi_x}\left[\dxi_x^2 |\dxi|+\ddxi_x |\dxi| - \dxi_x \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{3}}\right)\right]
\end{equation}$
$\begin{equation}
0 = e^{\xi_x}\left[\dxi_x \dxi_y |\dxi|+\ddxi_y |\dxi| - \dxi_y \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{3}}\right)\right]
\end{equation}$
And there is symmetry for y=z.

With some simple cancellation, (1) becomes:
$\begin{equation}
1 = \dxi_x^2 |\dxi|+\ddxi_x |\dxi| - \dxi_x \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{3}}\right)
\end{equation}$
And (2) becomes: 
$\begin{equation}
0 = \dxi_x \dxi_y |\dxi|+\ddxi_y |\dxi| - \dxi_y \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{3}}\right)
\end{equation}$
$$= \dxi_x \dxi_y+\ddxi_y - \dxi_y \left(\frac{\dxi_x\ddxi_x+\dxi_y\ddxi_y+\dxi_z\ddxi_z}{|\dxi|^{4}}\right) $$
I don't think I can say anything else meaningful without pure computation.