# Construtor-de-Casa-UNITY
Essa ferramenta serve para facilitar a criação de casas, apartamentos, etc para unity, com atalhos que facilitam para fazer buracos de portas, encaixar paredes, etc. Requer o ProBuilder e seus recursos experimentais ativados.

## Atalhos do projeto

| Atalho | O que faz |
|---|---|
| `Ctrl + G` | Inverte as dimensões X e Z dos objetos selecionados, com rotação de 90° no eixo Y. |
| `Ctrl + Alt + E` | Abre a ferramenta experimental Boolean (CSG) do ProBuilder. |
| `Ctrl + Shift + X` | Faz buracos: subtrai os objetos menores selecionados do objeto de maior volume. Requer pelo menos dois objetos selecionados e os recursos experimentais do ProBuilder ativados. |
| `Ctrl + L` | Encosta a parede selecionada no canto da parede com malha mais próxima. Repetir o atalho percorre as posições de encaixe. |
| `Ctrl + Shift + L` | Encosta a base do objeto selecionado no chão (`Y = 0`) ou no topo do apoio renderizado mais alto logo abaixo dele. |
| `Ctrl + M` | Centraliza o objeto selecionado no meio da parede. Requer o componente `JanelaSnap`. |

`Ctrl + L`, `Ctrl + Shift + L` e `Ctrl + M` são processados na Scene View. Os comandos de encaixe também estão disponíveis em `Ferramentas > Colar Parede` e `Ferramentas > Encostar no chão ou apoio`.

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
