
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180004ab0(longlong param_1,uint *param_2,uint *param_3)

{
  byte *pbVar1;
  int iVar2;
  int iVar3;
  uint uVar4;
  undefined1 *puVar5;
  uint uVar6;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [4];
  undefined1 uStack_64;
  undefined1 uStack_63;
  undefined1 uStack_62;
  undefined1 uStack_61;
  undefined1 uStack_60;
  undefined1 uStack_5f;
  char cStack_5e;
  undefined1 uStack_5d;
  char cStack_5c;
  undefined1 uStack_5b;
  undefined1 uStack_5a;
  undefined1 uStack_59;
  undefined1 uStack_58;
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((*param_2 < 2) || (pbVar1 = (byte *)(param_1 + 1), 0x1f < *pbVar1)) goto code_r0x000180004c52;
  if (*param_2 < *pbVar1 + 2) goto code_r0x000180004c52;
  uVar6 = 0;
  uVar4 = 1;
  if (*pbVar1 != 0) {
    puVar5 = auStack_68;
    do {
      iVar2 = func_0x000180006684(puVar5[(param_1 - (longlong)auStack_68) + 2]);
      if (iVar2 == -1) goto code_r0x000180004c52;
      *puVar5 = (char)iVar2;
      uVar6 = uVar6 + 1;
      puVar5 = puVar5 + 1;
    } while (uVar6 < *pbVar1);
  }
  *param_2 = uVar6 + 2;
  iVar2 = func_0x000180004a40(auStack_68[0]);
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(auStack_68[1]);
  uVar6 = iVar3 + iVar2 * 2;
  *param_3 = uVar6;
  if (99 < uVar6) goto code_r0x000180004c52;
  iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),auStack_68[2]));
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(auStack_68[3]);
  uVar6 = iVar3 + iVar2 * 2;
  param_3[1] = uVar6;
  if (0xc < uVar6) goto code_r0x000180004c52;
  iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),uStack_64));
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(uStack_63);
  uVar6 = iVar3 + iVar2 * 2;
  param_3[2] = uVar6;
  if (0x1f < uVar6) goto code_r0x000180004c52;
  iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),uStack_62));
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(uStack_61);
  uVar6 = iVar3 + iVar2 * 2;
  param_3[3] = uVar6;
  if (0x17 < uVar6) goto code_r0x000180004c52;
  iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),uStack_60));
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(uStack_5f);
  uVar6 = iVar3 + iVar2 * 2;
  param_3[4] = uVar6;
  if (0x3b < uVar6) goto code_r0x000180004c52;
  param_3[5] = 0;
  param_3[8] = 0;
  param_3[7] = 0;
  param_3[6] = 0;
  if (cStack_5e == 'Z') goto code_r0x000180004c52;
  if (cStack_5e == '+') {
    uVar4 = 0;
code_r0x000180004caa:
    param_3[6] = uVar4;
    iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),uStack_5d));
    iVar2 = iVar2 * 5;
    iVar3 = func_0x000180004a40(cStack_5c);
    uVar4 = iVar3 + iVar2 * 2;
    param_3[7] = uVar4;
    if (0x17 < uVar4) goto code_r0x000180004c52;
    iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar4 >> 8),uStack_5b));
    uStack_58 = uStack_5a;
  }
  else {
    if (cStack_5e == '-') goto code_r0x000180004caa;
    iVar2 = func_0x000180004a40();
    iVar2 = iVar2 * 5;
    iVar3 = func_0x000180004a40(uStack_5d);
    uVar6 = iVar3 + iVar2 * 2;
    param_3[5] = uVar6;
    if ((0x3b < uVar6) || (cStack_5c == 'Z')) goto code_r0x000180004c52;
    if (cStack_5c == '+') {
      uVar4 = 0;
    }
    else if (cStack_5c != '-') goto code_r0x000180004c52;
    param_3[6] = uVar4;
    iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar6 >> 8),uStack_5b));
    iVar2 = iVar2 * 5;
    iVar3 = func_0x000180004a40(uStack_5a);
    uVar4 = iVar3 + iVar2 * 2;
    param_3[7] = uVar4;
    if (0x17 < uVar4) goto code_r0x000180004c52;
    iVar2 = func_0x000180004a40(CONCAT31((int3)(uVar4 >> 8),uStack_59));
  }
  iVar2 = iVar2 * 5;
  iVar3 = func_0x000180004a40(uStack_58);
  param_3[8] = iVar3 + iVar2 * 2;
code_r0x000180004c52:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_88);
  return;
}

