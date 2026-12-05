
char * FUN_180001dd4(longlong param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  
  pcVar3 = pcRam000000018085d220;
  if (param_2 == (char *)0x0) {
code_r0x000180001de9:
    pcRam000000018085d220 = pcVar3;
    param_2 = (char *)0x0;
  }
  else {
    iVar2 = func_0x0001807460ac(param_2,&UNK_180776688,4);
    if (iVar2 == 0) {
      *(undefined4 *)(param_1 + 0x18) = 2;
    }
    else {
      iVar2 = func_0x0001807460ac(param_2,&UNK_180776680,5);
      if (iVar2 == 0) {
        *(undefined4 *)(param_1 + 0x18) = 0;
        return param_2 + 5;
      }
      iVar2 = func_0x0001807460ac(param_2,&UNK_180776678,4);
      if (iVar2 != 0) {
        cVar1 = *param_2;
        if (cVar1 == '\"') {
          pcVar3 = (char *)FUN_18000154c(param_1,param_2);
          return pcVar3;
        }
        if ((cVar1 == '-') || (('/' < cVar1 && (cVar1 < ':')))) {
          pcVar3 = (char *)FUN_1800011c8(param_1,param_2);
          return pcVar3;
        }
        if (cVar1 == '[') {
          pcVar3 = (char *)FUN_1800018ec(param_1,param_2);
          return pcVar3;
        }
        pcVar3 = param_2;
        if (cVar1 == '{') {
          pcVar3 = (char *)FUN_180001f48(param_1,param_2);
          return pcVar3;
        }
        goto code_r0x000180001de9;
      }
      *(undefined4 *)(param_1 + 0x18) = 1;
      *(undefined4 *)(param_1 + 0x28) = 1;
    }
    param_2 = param_2 + 4;
  }
  return param_2;
}

