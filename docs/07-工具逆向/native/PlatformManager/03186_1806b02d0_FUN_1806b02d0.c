
char * FUN_1806b02d0(longlong param_1,undefined8 param_2,undefined8 *param_3,undefined4 param_4)

{
  char cVar1;
  char *pcVar2;
  char *pcVar3;
  undefined *puVar4;
  
  pcVar2 = (char *)FUN_1806ae940(param_2,param_4);
  if ((pcVar2 != (char *)0x0) && (*pcVar2 != '\0')) {
    if (param_3 != (undefined8 *)0x0) {
      FUN_1806ae7f0(param_3,pcVar2,param_4);
      *(undefined8 *)(param_1 + 8) = *param_3;
    }
    pcVar3 = (char *)FUN_1806aea20(pcVar2,param_1 + 0x20);
    if ((pcVar3 != (char *)0x0) && (*pcVar3 != '\0')) {
      pcVar2 = (char *)FUN_1806ae940(pcVar3,param_4);
      if ((pcVar2 == (char *)0x0) || (*pcVar2 != '=')) {
        if (*(longlong *)(param_1 + 0x18) == 0) {
          return (char *)0x0;
        }
        FUN_1806af410(*(longlong *)(param_1 + 0x18),6,pcVar2,param_3,param_4);
        return (char *)0x0;
      }
      pcVar2 = (char *)FUN_1806ae940(pcVar2 + 1,param_4);
      if ((pcVar2 != (char *)0x0) && (cVar1 = *pcVar2, cVar1 != '\0')) {
        if (cVar1 == '\'') {
          puVar4 = &UNK_1807eca34;
        }
        else {
          if (cVar1 != '\"') {
            FUN_1806aba90(param_1 + 0x28,&UNK_1807c90ad,0);
            while( true ) {
              if (*pcVar2 == '\0') {
                return pcVar2;
              }
              cVar1 = FUN_1806ae6b0();
              if (cVar1 != '\0') {
                return pcVar2;
              }
              cVar1 = *pcVar2;
              if (cVar1 == '/') {
                return pcVar2;
              }
              if (cVar1 == '>') break;
              if ((cVar1 == '\'') || (cVar1 == '\"')) {
                if (*(longlong *)(param_1 + 0x18) != 0) {
                  FUN_1806af410(*(longlong *)(param_1 + 0x18),6,pcVar2,param_3,param_4);
                }
                return (char *)0x0;
              }
              FUN_1806abbf0(param_1 + 0x28);
              pcVar2 = pcVar2 + 1;
              if (pcVar2 == (char *)0x0) {
                return (char *)0x0;
              }
            }
            return pcVar2;
          }
          puVar4 = &UNK_1807ec9e8;
        }
        pcVar2 = (char *)FUN_1806aedb0(pcVar2 + 1,param_1 + 0x28,0,puVar4);
        return pcVar2;
      }
    }
    if (*(longlong *)(param_1 + 0x18) != 0) {
      FUN_1806af410(*(longlong *)(param_1 + 0x18),6,pcVar2,param_3,param_4);
    }
  }
  return (char *)0x0;
}

