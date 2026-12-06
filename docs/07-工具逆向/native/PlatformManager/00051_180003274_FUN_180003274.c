
void FUN_180003274(longlong param_1,undefined4 *param_2,int param_3)

{
  undefined1 uVar1;
  undefined4 *puVar2;
  longlong lVar3;
  longlong lVar4;
  uint uVar5;
  longlong lVar6;
  int iVar7;
  uint *puVar8;
  uint uVar9;
  uint uVar10;
  undefined4 uStackX_18;
  
  uVar5 = 4;
  iVar7 = 10;
  if (param_3 == 0xc0) {
    uVar5 = 6;
    iVar7 = 0xc;
  }
  else if (param_3 == 0x100) {
    uVar5 = 8;
    iVar7 = 0xe;
  }
  lVar6 = (longlong)(int)uVar5;
  uVar9 = 0;
  if (uVar5 != 0) {
    puVar2 = param_2;
    lVar3 = lVar6;
    do {
      *puVar2 = *(undefined4 *)((param_1 - (longlong)param_2) + (longlong)puVar2);
      puVar2 = puVar2 + 1;
      lVar3 = lVar3 + -1;
      uVar9 = uVar5;
    } while (lVar3 != 0);
  }
  uVar10 = iVar7 * 4 + 4;
  if (uVar9 < uVar10) {
    puVar8 = param_2 + ((int)uVar9 - lVar6);
    do {
      uStackX_18 = puVar8[lVar6 + -1];
      if ((int)uVar9 % (int)uVar5 == 0) {
        uVar1 = (undefined1)uStackX_18;
        uStackX_18._1_3_ = (undefined3)(uStackX_18 >> 8);
        uStackX_18 = CONCAT13(uVar1,uStackX_18._1_3_);
        lVar3 = 0;
        do {
          lVar4 = lVar3 + 1;
          *(byte *)((longlong)&uStackX_18 + lVar3) =
               *(byte *)(((ulonglong)(uint)*(byte *)((longlong)&uStackX_18 + lVar3) &
                         0xfffffffffffffff0) +
                         (ulonglong)(*(byte *)((longlong)&uStackX_18 + lVar3) & 0xf) + 0x180852310)
               ^ 0xb4;
          lVar3 = lVar4;
        } while (lVar4 < 4);
        uStackX_18 = uStackX_18 ^ *(uint *)((longlong)((int)uVar9 / (int)uVar5) * 4 + 0x18085250c);
      }
      else if ((6 < uVar5) && ((int)uVar9 % (int)uVar5 == 4)) {
        lVar3 = 0;
        do {
          lVar4 = lVar3 + 1;
          *(byte *)((longlong)&uStackX_18 + lVar3) =
               *(byte *)(((ulonglong)(uint)*(byte *)((longlong)&uStackX_18 + lVar3) &
                         0xfffffffffffffff0) +
                         (ulonglong)(*(byte *)((longlong)&uStackX_18 + lVar3) & 0xf) + 0x180852310)
               ^ 0xb4;
          lVar3 = lVar4;
        } while (lVar4 < 4);
      }
      uVar9 = uVar9 + 1;
      puVar8[lVar6] = uStackX_18 ^ *puVar8;
      puVar8 = puVar8 + 1;
    } while ((int)uVar9 < (int)uVar10);
  }
  return;
}

