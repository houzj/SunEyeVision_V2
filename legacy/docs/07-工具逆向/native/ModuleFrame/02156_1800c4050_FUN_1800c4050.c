
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined2 * FUN_1800c4050(undefined8 param_1,undefined2 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  int iVar3;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar4;
  
  *(undefined8 *)(param_2 + 0xc) = 7;
  *(undefined8 *)(param_2 + 8) = 0;
  *param_2 = 0;
  FUN_18003f2e0(param_2,&DAT_18021eee0,0);
  cVar1 = FUN_1800c3fb0(param_1,param_3,param_2);
  if (cVar1 == '\0') {
    iVar3 = 20000;
    cVar1 = FUN_1800c3e40(param_1,100);
    if (cVar1 == '\0') {
      while( true ) {
        cVar1 = FUN_1800c3fb0(param_1,param_3,param_2);
        uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
        if (cVar1 != '\0') break;
        iVar3 = iVar3 + -100;
        if (iVar3 < 0) {
          cVar1 = FUN_18001dbc0(4);
          if (cVar1 != '\0') {
            uVar2 = FUN_18001db50();
            FUN_180015b40(uVar2,4,"[%s@%d] Can\'t find module path in %dms",
                          "CModulePathResolver::FindModulePath",0xb8,CONCAT44(uVar4,20000));
          }
          break;
        }
        cVar1 = FUN_1800c3e40(param_1,100);
        if (cVar1 != '\0') break;
      }
    }
    cVar1 = FUN_1800c3fb0(param_1,param_3,param_2);
    if ((cVar1 == '\0') && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      uVar2 = FUN_18003ee00(param_3);
      FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Can\'t find module[%s] path ",
                    "CModulePathResolver::FindModulePath",0xbf,uVar2);
    }
  }
  return param_2;
}

