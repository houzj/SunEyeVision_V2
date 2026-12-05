
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18071f590(undefined8 *param_1,longlong param_2,undefined8 *param_3,longlong param_4)

{
  longlong *plVar1;
  longlong lVar2;
  ulonglong uVar3;
  byte bVar4;
  byte bVar5;
  int iVar6;
  int iVar7;
  uint uVar8;
  uint uVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong lVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined8 uVar16;
  undefined1 *puVar17;
  undefined1 *puVar18;
  ulonglong uVar19;
  undefined1 *puVar20;
  bool bVar21;
  undefined1 auStack_108 [32];
  undefined1 auStack_e8 [8];
  undefined8 *puStack_e0;
  undefined8 uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  ulonglong uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  ulonglong uStack_a0;
  ulonglong uStack_98;
  undefined1 auStack_90 [56];
  ulonglong uStack_58;
  
  uStack_d8 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  lVar10 = param_2 - (longlong)param_1 >> 3;
  puStack_e0 = param_3;
joined_r0x00018071f5d9:
  do {
    lVar2 = lVar10;
    if (lVar2 < 1) {
      FUN_180745b60(uStack_58 ^ (ulonglong)auStack_108);
      return;
    }
    lVar10 = lVar2 / 2;
    uVar16 = param_1[lVar10];
    plVar1 = (longlong *)*puStack_e0;
    plVar11 = (longlong *)(**(code **)(*plVar1 + 0xa8))(plVar1);
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4)) {
    case 1:
      iVar6 = (**(code **)(*plVar11 + 0x80))(plVar11,plVar1,param_4);
      iVar7 = (**(code **)(*plVar11 + 0x80))(plVar11,uVar16,param_4);
      bVar21 = iVar6 < iVar7;
      break;
    case 2:
      lVar12 = (**(code **)(*plVar11 + 0x88))(plVar11,plVar1,param_4);
      lVar13 = (**(code **)(*plVar11 + 0x88))(plVar11,uVar16,param_4);
      bVar21 = lVar12 < lVar13;
      break;
    case 3:
      uVar9 = (**(code **)(*plVar11 + 0x90))(plVar11,plVar1,param_4);
      uVar8 = (**(code **)(*plVar11 + 0x90))(plVar11,uVar16,param_4);
      bVar21 = uVar9 < uVar8;
      break;
    case 4:
      uVar14 = (**(code **)(*plVar11 + 0x98))(plVar11,plVar1,param_4);
      uVar15 = (**(code **)(*plVar11 + 0x98))(plVar11,uVar16,param_4);
      bVar21 = uVar14 < uVar15;
      break;
    default:
      goto code_r0x00018071f81f;
    case 7:
      bVar4 = (**(code **)(*plVar11 + 0xb0))(plVar11,plVar1,param_4);
      bVar5 = (**(code **)(*plVar11 + 0xb0))(plVar11,uVar16,param_4);
      bVar21 = bVar4 < bVar5;
      break;
    case 9:
      (**(code **)(*plVar11 + 0xb8))(plVar11,&uStack_d0,plVar1);
      (**(code **)(*plVar11 + 0xb8))(plVar11,&uStack_b0,uVar16,param_4);
      uVar3 = uStack_a0;
      uVar15 = uStack_b8;
      uVar14 = uStack_c0;
      puVar20 = (undefined1 *)CONCAT71(uStack_af,uStack_b0);
      puVar18 = &uStack_b0;
      if (0xf < uStack_98) {
        puVar18 = puVar20;
      }
      puVar17 = &uStack_d0;
      if (0xf < uStack_b8) {
        puVar17 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
      }
      uVar19 = uStack_a0;
      if (uStack_c0 < uStack_a0) {
        uVar19 = uStack_c0;
      }
      if (uVar19 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = func_0x00018074660a(puVar17,puVar18);
        puVar20 = (undefined1 *)CONCAT71(uStack_af,uStack_b0);
      }
      if (uVar9 == 0) {
        if (uVar14 < uVar3) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar14 != uVar3);
        }
      }
      bVar21 = (int)uVar9 < 0;
      if (0xf < uStack_98) {
        func_0x000180745cac(puVar20);
        uVar15 = uStack_b8;
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      if (0xf < uVar15) {
        func_0x000180745cac(CONCAT71(uStack_cf,uStack_d0));
      }
      uStack_b8 = 0xf;
      uStack_c0 = 0;
      uStack_d0 = 0;
    }
    if (!bVar21) {
      param_1 = param_1 + lVar10 + 1;
      lVar10 = lVar2 + (-1 - lVar10);
    }
  } while( true );
code_r0x00018071f81f:
  auStack_e8[0] = 0;
  uVar16 = func_0x0001806e5510(auStack_90,2,&UNK_180770460,0x683);
  uVar16 = FUN_1806e5700(uVar16,&UNK_1807709a8);
  func_0x0001806e5630(auStack_e8,uVar16);
  FUN_1806e55d0(auStack_90);
  goto joined_r0x00018071f5d9;
}

