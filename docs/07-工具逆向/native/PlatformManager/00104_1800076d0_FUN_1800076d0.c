
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800076d0(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_268 [32];
  undefined8 uStack_248;
  undefined8 uStack_240;
  undefined8 uStack_238;
  undefined8 uStack_230;
  undefined8 auStack_228 [2];
  undefined4 auStack_218 [2];
  undefined8 uStack_210;
  undefined4 uStack_208;
  undefined4 uStack_204;
  undefined4 auStack_1e0 [2];
  undefined4 *puStack_1d8;
  undefined4 uStack_1d0;
  undefined4 uStack_1cc;
  undefined4 uStack_1a8;
  longlong lStack_1a0;
  undefined4 uStack_198;
  undefined4 uStack_194;
  undefined4 auStack_168 [2];
  undefined1 *puStack_160;
  undefined4 uStack_158;
  undefined4 uStack_154;
  undefined4 uStack_130;
  undefined1 *puStack_128;
  undefined4 uStack_120;
  undefined4 uStack_11c;
  undefined4 uStack_f8;
  undefined8 uStack_f0;
  undefined4 uStack_e8;
  undefined4 uStack_e4;
  undefined1 auStack_b8 [64];
  undefined1 auStack_78 [64];
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_268;
  lVar2 = func_0x0001807466ac(1,0x210);
  if (lVar2 != 0) {
    uStack_154 = 0;
    uStack_11c = 0;
    uStack_f0 = 0;
    uStack_e8 = 0;
    uStack_e4 = 0;
    puStack_160 = auStack_78;
    uStack_158 = 0x10;
    uStack_120 = 0x10;
    puStack_128 = auStack_b8;
    auStack_168[0] = 7;
    uStack_130 = 7;
    uStack_f8 = 6;
    iVar1 = (*pcRam00000001808535a0)(auStack_228);
    if (iVar1 == 0) {
      uStack_230 = 0;
      uStack_204 = 0;
      uStack_238 = 0;
      uStack_240 = 0;
      uStack_1cc = 0;
      uStack_194 = 0;
      auStack_218[0] = 2;
      uStack_1d0 = 2;
      auStack_1e0[0] = 0xd;
      uStack_210 = auStack_228[0];
      uStack_208 = 1;
      uStack_1a8 = 5;
      uStack_198 = 0x210;
      uStack_248 = auStack_228[0];
      puStack_1d8 = auStack_168;
      lStack_1a0 = lVar2;
      iVar1 = FUN_1800048f8(param_1,param_2,2,1);
      if (iVar1 == 0) {
        iVar1 = (*pcRam00000001808535f0)(auStack_228[0],0);
        if (iVar1 == 0) {
          uStack_248 = CONCAT44(uStack_248._4_4_,1);
          iVar1 = FUN_1800043f0(param_1,param_2,auStack_218,3);
          if (iVar1 == 0) {
            param_1 = lStack_1a0;
            param_2 = uStack_198;
          }
        }
        FUN_1800074a4(param_1,param_2,param_3,0);
      }
      else {
        uStack_248 = CONCAT44(uStack_248._4_4_,1);
        iVar1 = FUN_1800043f0(param_1,param_2,auStack_1e0,2);
        if (iVar1 == 0) {
          FUN_1800072f8(lStack_1a0,uStack_198,param_3,0);
        }
      }
      (*pcRam00000001808535b0)(auStack_228[0]);
    }
    func_0x00018074608e(lVar2);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_268);
  return;
}

