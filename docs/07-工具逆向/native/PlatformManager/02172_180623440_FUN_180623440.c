
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180623440(longlong param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 auStack_198 [32];
  undefined8 uStack_178;
  int *piStack_170;
  undefined8 uStack_168;
  int iStack_158;
  undefined1 auStack_154 [300];
  ulonglong uStack_28;
  
  uStack_168 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar4 = FUN_18057a310();
    uStack_178 = CONCAT44(uStack_178._4_4_,0x1206);
    FUN_18057a4b0(uVar4,2,&UNK_1807e08a8,&UNK_1807e07d8);
  }
  uVar2 = FUN_18058b7a0(param_1 + 0x7fc1c);
  _snprintf(param_2,param_3 + -1,&UNK_1807e08a0,uVar2);
  iStack_158 = 0;
  func_0x000180746610(auStack_154,0,0x124);
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  piStack_170 = &iStack_158;
  uStack_178 = 0;
  iVar3 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2);
  if (iVar3 == 0) {
    if (iStack_158 != 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18057a310();
        piStack_170 = (int *)CONCAT44(piStack_170._4_4_,iStack_158);
        uStack_178 = CONCAT44(uStack_178._4_4_,0x1cd);
        FUN_18057a4b0(uVar4,4,&UNK_1807eb260,&UNK_1807eb218);
      }
    }
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      piStack_170 = (int *)CONCAT44(piStack_170._4_4_,iVar3);
      uStack_178 = CONCAT44(uStack_178._4_4_,0x1c6);
      FUN_18057a4b0(uVar4,4,&UNK_1807eb1e8,&UNK_1807eb218);
    }
    iStack_158 = -0x1ffff900;
  }
  FUN_1806315f0(param_1,&iStack_158);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_198);
  return;
}

