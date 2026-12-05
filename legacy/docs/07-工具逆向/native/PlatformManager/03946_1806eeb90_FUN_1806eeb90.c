
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806eeb90(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined4 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined1 *puVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  undefined1 auStack_168 [32];
  undefined1 uStack_148;
  undefined1 auStack_147 [7];
  undefined8 uStack_140;
  longlong lStack_138;
  int iStack_130;
  undefined8 uStack_128;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  undefined8 uStack_110;
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined8 auStack_e0 [3];
  ulonglong uStack_c8;
  undefined1 auStack_c0 [56];
  undefined1 auStack_88 [56];
  ulonglong uStack_50;
  
  uStack_128 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  lVar9 = (longlong)(int)((param_4 - *(longlong *)(*(longlong *)(param_4 + 0x10) + 0x40)) / 0x30);
  iStack_130 = *(int *)(param_2 + *(int *)((longlong)param_1 + 0x2c) + lVar9 * 4);
  iVar1 = *(int *)(param_3 + *(int *)((longlong)param_1 + 0x2c) + lVar9 * 4);
  lVar6 = 0;
  lVar10 = 0;
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  lVar9 = lVar6;
  lStack_138 = param_4;
  if (iStack_130 != 0) {
    lVar9 = FUN_1806d5b00(param_1[1]);
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
    case 8:
      puVar4 = (undefined4 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = CONCAT44(uStack_140._4_4_,*puVar4);
      break;
    case 2:
      puVar5 = (undefined8 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 3:
      puVar4 = (undefined4 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = CONCAT44(uStack_140._4_4_,*puVar4);
      lVar6 = lVar10;
      break;
    case 4:
      puVar5 = (undefined8 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 5:
      puVar5 = (undefined8 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 6:
      puVar4 = (undefined4 *)FUN_1806e6490(param_1,param_2,lVar9);
      uStack_140 = CONCAT44(uStack_140._4_4_,*puVar4);
      lVar6 = lVar10;
      break;
    case 7:
      puVar7 = (undefined1 *)FUN_1806e6490(param_1,param_2,lVar9);
      auStack_147[0] = *puVar7;
      lVar6 = lVar10;
      break;
    case 9:
      puVar7 = (undefined1 *)(**(code **)(*param_1 + 0xb8))(param_1,&uStack_100,param_2,lVar9);
      if (&uStack_120 != puVar7) {
        if (0xf < uStack_108) {
          func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
        }
        uStack_108 = 0xf;
        uStack_110 = 0;
        uStack_120 = 0;
        FUN_180581c90(&uStack_120,puVar7);
      }
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      break;
    case 10:
      lVar6 = (**(code **)(*param_1 + 0x140))(param_1,param_2,lVar9,0);
      break;
    default:
      auStack_147[0] = 0;
      uVar8 = func_0x0001806e5510(auStack_88,3,&UNK_1807685a0,0x230);
      uVar2 = *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
      uVar8 = FUN_1806e5700(uVar8,&UNK_180768760);
      uVar8 = FUN_1806e5670(uVar8,uVar2);
      func_0x0001806e5630(auStack_147,uVar8);
      FUN_1806e55d0(auStack_88);
    }
  }
  if (iVar1 == 0) {
    (**(code **)(*param_1 + 0x40))(param_1,param_2,lStack_138);
  }
  else {
    lVar10 = FUN_1806d5b00(param_1[1],iVar1);
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar10 + 0x3c) * 4)) {
    case 1:
    case 8:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6950(param_1,param_2,lVar10,uVar8);
      break;
    case 2:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6ac0(param_1,param_2,lVar10,uVar8);
      break;
    case 3:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6950(param_1,param_2,lVar10,uVar8);
      break;
    case 4:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6ac0(param_1,param_2,lVar10,uVar8);
      break;
    case 5:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6ac0(param_1,param_2,lVar10,uVar8);
      break;
    case 6:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6950(param_1,param_2,lVar10,uVar8);
      break;
    case 7:
      uVar8 = FUN_1806e6490(param_1,param_3,lVar10);
      FUN_1806e6c30(param_1,param_2,lVar10,uVar8);
      break;
    case 9:
      uVar8 = (**(code **)(*param_1 + 0xb8))(param_1,auStack_e0,param_3,lVar10);
      (**(code **)(*param_1 + 0x118))(param_1,param_2,lVar10,uVar8);
      if (0xf < uStack_c8) {
        func_0x000180745cac(auStack_e0[0]);
      }
      break;
    case 10:
      lVar3 = *param_1;
      uVar8 = (**(code **)(lVar3 + 0x140))(param_1,param_3,lVar10,0);
      (**(code **)(lVar3 + 0x138))(param_1,param_2,uVar8,lVar10);
      break;
    default:
      uStack_148 = 0;
      uVar8 = func_0x0001806e5510(auStack_c0,3,&UNK_1807685a0,0x252);
      uVar2 = *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar10 + 0x3c) * 4);
      uVar8 = FUN_1806e5700(uVar8,&UNK_180768760);
      uVar8 = FUN_1806e5670(uVar8,uVar2);
      func_0x0001806e5630(&uStack_148,uVar8);
      FUN_1806e55d0(auStack_c0);
    }
  }
  if (iStack_130 == 0) {
    (**(code **)(*param_1 + 0x40))(param_1,param_3,lStack_138);
  }
  else {
    switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
    case 8:
      FUN_1806e6950(param_1,param_3,lVar9,&uStack_140);
      break;
    case 2:
      FUN_1806e6ac0(param_1,param_3,lVar9,&uStack_140);
      break;
    case 3:
      FUN_1806e6950(param_1,param_3,lVar9,&uStack_140);
      break;
    case 4:
      FUN_1806e6ac0(param_1,param_3,lVar9,&uStack_140);
      break;
    case 5:
      FUN_1806e6ac0(param_1,param_3,lVar9,&uStack_140);
      break;
    case 6:
      FUN_1806e6950(param_1,param_3,lVar9,&uStack_140);
      break;
    case 7:
      FUN_1806e6c30(param_1,param_3,lVar9,auStack_147);
      break;
    case 9:
      (**(code **)(*param_1 + 0x118))(param_1,param_3,lVar9,&uStack_120);
      break;
    case 10:
      (**(code **)(*param_1 + 0x138))(param_1,param_3,lVar6,lVar9);
      break;
    default:
      uStack_148 = 0;
      uVar8 = func_0x0001806e5510(auStack_c0,3,&UNK_1807685a0,0x272);
      uVar2 = *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
      uVar8 = FUN_1806e5700(uVar8,&UNK_180768760);
      uVar8 = FUN_1806e5670(uVar8,uVar2);
      func_0x0001806e5630(&uStack_148,uVar8);
      FUN_1806e55d0(auStack_c0);
    }
  }
  if (0xf < uStack_108) {
    func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_168);
  return;
}

