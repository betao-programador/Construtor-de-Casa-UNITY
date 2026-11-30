# Construtor-de-Casa-UNITY
Essa ferramenta serve para facilitar a criação de casas, apartamentos, etc para unity, com atalhos que facilitam para fazer buracos de portas, encaixar paredes, etc. Requer o ProBuilder e seus recursos experimentais ativados.

### Observação — CSG Booleano Experimental

O CSG Booleano utilizado pelo construtor de paredes é considerado **experimental** porque a operação de subtração trabalha apenas com a geometria dos objetos. Ela não possui informações sobre a intenção da construção, como saber que determinado objeto representa uma porta ou uma janela, nem qual resultado geométrico é esperado para cada tipo de abertura.

Em algumas combinações de cortes, o algoritmo pode reconstruir a geometria de maneira inesperada, criando muitos triângulos, microfaces ou faces que não deveriam existir. A ordem em que os cortes são realizados também pode influenciar o resultado.

Durante os testes, operações com vários objetos do mesmo tipo, como várias portas ou várias janelas, apresentaram comportamento geralmente estável. Combinações de portas e janelas na mesma parede também podem funcionar normalmente, porém existem casos em que a geometria resultante apresenta imperfeições.

Como não foi identificada uma regra capaz de prever com segurança quais combinações causarão problemas, a ferramenta **não bloqueia nenhuma operação nem impede a combinação de diferentes tipos de abertura**.

Recomenda-se, quando possível:

* Executar `Ctrl + Shift + X` com um corte por vez quando a geometria resultante apresentar problemas.
* Como alternativa, realizar os cortes em grupos de objetos semelhantes, como portas ou janelas.
* Verificar visualmente a parede após operações com múltiplos cortes.
* Caso uma combinação produza uma geometria incorreta, desfazer a operação e tentar realizar os cortes individualmente ou em outra ordem.

Essas limitações são conhecidas e fazem parte do caráter experimental do recurso. O objetivo é permitir que a ferramenta seja utilizada mesmo nos casos em que o resultado seja válido, sem restringir operações que podem funcionar corretamente.
