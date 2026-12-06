
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180652510(undefined8 *param_1)

{
  byte bVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  byte bVar8;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  undefined8 *puStack_f0;
  undefined8 uStack_e8;
  undefined8 uStack_d8;
  undefined4 uStack_d0;
  undefined4 uStack_cc;
  undefined4 uStack_c8;
  undefined4 uStack_c4;
  byte abStack_38 [16];
  ulonglong uStack_28;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  uVar6 = 0;
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  uStack_f8 = 1;
  uStack_d0 = 0x67452301;
  uStack_cc = 0xefcdab89;
  uStack_c8 = 0x98badcfe;
  uStack_c4 = 0x10325476;
  uStack_d8 = 0;
  puStack_f0 = param_1;
  FUN_1806522f0(&uStack_d8);
  FUN_1806523c0(abStack_38,&uStack_d8);
  uVar7 = uVar6;
  do {
    bVar8 = abStack_38[uVar7];
    bVar1 = bVar8 >> 4;
    if (bVar1 < 10) {
      cVar3 = bVar1 + 0x30;
    }
    else {
      cVar3 = bVar1 + 0x57;
    }
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    uVar5 = uVar6;
    if ((undefined1 *)((longlong)puVar4 + param_1[2]) != (undefined1 *)0x0) {
      uVar5 = ((longlong)puVar4 + param_1[2]) - (longlong)puVar2;
    }
    FUN_1806526f0(param_1,uVar5,1,cVar3);
    bVar8 = bVar8 & 0xf;
    if (bVar8 < 10) {
      cVar3 = bVar8 + 0x30;
    }
    else {
      cVar3 = bVar8 + 0x57;
    }
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    uVar5 = uVar6;
    if ((longlong)puVar4 + param_1[2] != 0) {
      uVar5 = ((longlong)puVar4 + param_1[2]) - (longlong)puVar2;
    }
    FUN_1806526f0(param_1,uVar5,1,cVar3);
    uVar7 = uVar7 + 1;
  } while (uVar7 < 0x10);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_118);
  return;
}

