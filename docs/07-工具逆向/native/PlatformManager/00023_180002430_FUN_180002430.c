
longlong FUN_180002430(undefined8 param_1,undefined8 *param_2,int param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  char *pcVar3;
  
  lVar1 = FUN_180001128();
  pcRam000000018085d220 = (char *)0x0;
  if (lVar1 != 0) {
    uVar2 = func_0x0001800018d4(param_1);
    pcVar3 = (char *)FUN_180001dd4(lVar1,uVar2);
    if (pcVar3 == (char *)0x0) {
      FUN_180001158(lVar1);
    }
    else {
      if ((param_3 == 0) || (pcVar3 = (char *)func_0x0001800018d4(pcVar3), *pcVar3 == '\0')) {
        if (param_2 == (undefined8 *)0x0) {
          return lVar1;
        }
        *param_2 = pcVar3;
        return lVar1;
      }
      FUN_180001158(lVar1);
      pcRam000000018085d220 = pcVar3;
    }
  }
  return 0;
}

