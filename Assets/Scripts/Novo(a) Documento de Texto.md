
# OnNetworkSpawn()
A funçãop OnnetworkSpawn executa assim que o  objeto é acriado. Como ele vai ser anexado ao objeto Player, assim que o cliente entra e o Player é instanciado esse função é chamada.
Nela temos um If que verifica e executa somente  se o objeto que possui esse script for um cliente e não um servidor ou host.

# Atributo SendTo.Server e Função TestServerRpc
O atributo SenTo.Server indica que essa função foi feita por um cliente mas deve ser executada no servidor

# Atributo SenTo.ClientAndHost e Função TestClientRPC
O aribuo SenTo.ClientAndHost  indica que é uma função feita por um servidor e executada nos clientes e no host

# If IsOwner
Não entendi muito bem porém ele serve para que outros player nao executem a mesma função através da ação de um outro jogador. Por exemplo  um jogador  aperta o espaço para pular e todos os outros pulam junto.