
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800845d0(longlong param_1,int param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  undefined1 auStack_3b8 [32];
  undefined8 *puStack_398;
  undefined4 *puStack_390;
  undefined8 uStack_388;
  undefined8 uStack_380;
  undefined4 auStack_378 [2];
  undefined8 uStack_370;
  undefined8 uStack_368;
  undefined4 uStack_360;
  undefined4 uStack_35c;
  undefined1 auStack_358 [272];
  undefined1 auStack_248 [272];
  undefined1 auStack_138 [272];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_3b8;
  *param_3 = 0;
  uStack_370 = 0;
  uStack_368 = 0;
  puStack_398 = &uStack_370;
  iVar1 = RegOpenKeyExA(0xffffffff80000002,&UNK_1807784e0,0,0x20019);
  if (iVar1 == 0) {
    iVar1 = 0;
    while( true ) {
      uStack_380 = 0;
      uStack_388 = 0;
      puStack_390 = (undefined4 *)0x0;
      puStack_398 = (undefined8 *)0x0;
      auStack_378[0] = 0x104;
      iVar2 = RegEnumKeyExA(uStack_370,iVar1,auStack_248,auStack_378);
      if (iVar2 != 0) break;
      func_0x0001807466a6(auStack_358,&UNK_1807784e0);
      func_0x0001807466ca(auStack_358,auStack_248);
      puStack_398 = &uStack_368;
      iVar2 = RegOpenKeyExA(0xffffffff80000002,auStack_358,0,0x20019);
      if (iVar2 == 0) {
        puStack_390 = &uStack_360;
        puStack_398 = (undefined8 *)auStack_138;
        uStack_35c = 1;
        uStack_360 = 0x104;
        iVar2 = RegQueryValueExA(uStack_368,&UNK_1807784d0,0,&uStack_35c);
        if ((iVar2 == 0) && (*param_3 < param_2)) {
          iVar2 = FUN_180084498(auStack_138,param_1 + (longlong)*param_3 * 6);
          if (iVar2 == 0) {
            *param_3 = *param_3 + 1;
          }
        }
        RegCloseKey(uStack_368);
      }
      iVar1 = iVar1 + 1;
    }
    RegCloseKey(uStack_370);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_3b8);
  return;
}

