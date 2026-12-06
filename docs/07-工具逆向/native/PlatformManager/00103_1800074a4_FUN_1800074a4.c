
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800074a4(undefined8 param_1,undefined4 param_2,undefined4 *param_3,longlong param_4)

{
  uint uVar1;
  int iVar2;
  undefined1 auStack_1e8 [32];
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  undefined8 uStack_1a8;
  undefined8 *puStack_1a0;
  undefined8 *puStack_198;
  undefined4 auStack_188 [2];
  undefined8 uStack_180;
  undefined4 uStack_178;
  undefined4 uStack_174;
  undefined4 uStack_150;
  undefined1 *puStack_148;
  uint uStack_140;
  undefined4 uStack_13c;
  undefined1 auStack_d8 [144];
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1e8;
  uStack_1c8 = 0;
  puStack_198 = (undefined8 *)(param_3 + 6);
  puStack_1a0 = (undefined8 *)(param_3 + 4);
  iVar2 = FUN_180012f40(puStack_1a0,puStack_198,param_3 + 8,param_3 + 10);
  if (iVar2 != 0) goto code_r0x0001800075a5;
  iVar2 = (*pcRam00000001808535a0)(&uStack_1a8);
  if (iVar2 == 0) {
    uStack_1b0 = 0;
    uStack_1b8 = 0;
    uStack_1c0 = 0;
    uStack_1c8 = uStack_1a8;
    iVar2 = FUN_1800048f8(param_1,param_2,2,1);
    if ((iVar2 == 0) && (iVar2 = (*pcRam00000001808535f0)(uStack_1a8,1), iVar2 == 0)) {
      uStack_174 = 0;
      uStack_13c = 0;
      uStack_180 = uStack_1a8;
      puStack_148 = auStack_d8;
      auStack_188[0] = 2;
      uStack_178 = 1;
      uStack_150 = 5;
      uStack_140 = 0x84;
      uStack_1c8 = CONCAT44(uStack_1c8._4_4_,1);
      iVar2 = FUN_1800043f0(param_1,param_2,auStack_188);
      uVar1 = uStack_140;
      if (iVar2 == 0) {
        (*pcRam0000000180853630)(*(undefined8 *)(param_3 + 10),puStack_148,uStack_140);
        *param_3 = 1;
        if (param_4 == 0) {
          param_3[1] = 0;
          iVar2 = _UNK_180776cc0;
          while ((iVar2 != 0 &&
                 (*(uint *)(&UNK_180776cc0 + (longlong)(int)param_3[1] * 0x160) < uVar1))) {
            iVar2 = param_3[1] + 1;
            param_3[1] = iVar2;
            iVar2 = *(int *)(&UNK_180776cc0 + (longlong)iVar2 * 0x160);
          }
          if (*(int *)(&UNK_180776cc0 + (longlong)(int)param_3[1] * 0x160) == 0)
          goto code_r0x000180007575;
          *(undefined **)(param_3 + 2) = &UNK_180776cc0 + (longlong)(int)param_3[1] * 0x160;
        }
        else {
          param_3[1] = 0xffffffff;
          *(longlong *)(param_3 + 2) = param_4;
        }
        iVar2 = (*pcRam00000001808535c8)(*(undefined8 *)(param_3 + 8),1);
        if (iVar2 == 0) {
          (*pcRam00000001808535b0)(uStack_1a8);
          goto code_r0x0001800075a5;
        }
      }
    }
  }
code_r0x000180007575:
  uStack_1c8 = 0;
  FUN_180012fb4(*puStack_1a0,*puStack_198,*(undefined8 *)(param_3 + 8),*(undefined8 *)(param_3 + 10)
               );
  (*pcRam00000001808535b0)(uStack_1a8);
code_r0x0001800075a5:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1e8);
  return;
}

