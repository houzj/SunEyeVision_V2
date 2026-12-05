
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ee0c0(longlong *param_1,longlong *param_2,longlong *param_3,longlong param_4)

{
  undefined1 uVar1;
  undefined4 uVar2;
  undefined1 *puVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined4 *puVar7;
  undefined4 *puVar8;
  undefined1 *puVar9;
  undefined1 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  longlong *plVar17;
  longlong *plVar18;
  undefined1 auStack_e8 [32];
  undefined1 auStack_c8 [8];
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 auStack_80 [56];
  ulonglong uStack_48;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (*(int *)(param_4 + 0x40) == 3) {
    switch(*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) + -1) {
    case 0:
    case 7:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806bdee0(uVar5,uVar6);
      break;
    case 1:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806be320(uVar5,uVar6);
      break;
    case 2:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806bdff0(uVar5,uVar6);
      break;
    case 3:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806be430(uVar5,uVar6);
      break;
    case 4:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806be210(uVar5,uVar6);
      break;
    case 5:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806be100(uVar5,uVar6);
      break;
    case 6:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      FUN_1806be540(uVar5,uVar6);
      break;
    case 8:
      uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
      uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
      func_0x0001806e6e20(uVar5,uVar6);
      break;
    case 9:
      cVar4 = func_0x0001806e3890(param_4);
      if (cVar4 == '\0') {
        uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
        uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
        func_0x0001806e6e70(uVar5,uVar6);
      }
      else {
        uVar6 = func_0x0001806e6830(param_1,param_3,param_4);
        uVar6 = FUN_1806fcda0(uVar6);
        uVar5 = func_0x0001806e6830(param_1,param_2,param_4);
        uVar5 = FUN_1806fcda0(uVar5);
        func_0x0001806e6e70(uVar5,uVar6);
      }
      break;
    default:
      auStack_c8[0] = 0;
      uVar6 = func_0x0001806e5510(&uStack_b8,3,&UNK_1807685a0,0x1b7);
      uVar2 = *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180768760);
      uVar6 = FUN_1806e5670(uVar6,uVar2);
      func_0x0001806e5630(auStack_c8,uVar6);
      puVar9 = &uStack_b8;
code_r0x0001806ee740:
      FUN_1806e55d0(puVar9);
    }
  }
  else {
    switch(*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4) + -1) {
    case 0:
    case 7:
      puVar7 = (undefined4 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar8 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 1:
      puVar13 = (undefined8 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar14 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 2:
      puVar7 = (undefined4 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar8 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 3:
      puVar13 = (undefined8 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar14 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 4:
      puVar13 = (undefined8 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar14 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 5:
      puVar7 = (undefined4 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar8 = (undefined4 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 6:
      puVar9 = (undefined1 *)func_0x0001806e6830(param_1,param_3,param_4);
      puVar10 = (undefined1 *)func_0x0001806e6830(param_1,param_2,param_4);
      uVar1 = *puVar10;
      *puVar10 = *puVar9;
      *puVar9 = uVar1;
      break;
    case 8:
      lVar11 = func_0x0001806e92d0(param_1);
      lVar12 = func_0x0001806e92d0(param_1,param_3);
      plVar17 = (longlong *)func_0x0001806e6830(param_1,param_2,param_4);
      plVar18 = (longlong *)func_0x0001806e6830(param_1,param_3,param_4);
      if (lVar11 == lVar12) {
        lVar11 = *plVar17;
        *plVar17 = *plVar18;
        *plVar18 = lVar11;
      }
      else {
        plVar15 = (longlong *)func_0x0001806e6320(param_1,param_4);
        puVar9 = (undefined1 *)*plVar15;
        uStack_a0 = 0xf;
        uStack_a8 = 0;
        uStack_b8 = 0;
        FUN_180577f30(&uStack_b8,*plVar17,0,0xffffffffffffffff);
        puVar10 = (undefined1 *)*plVar18;
        puVar3 = (undefined1 *)*plVar17;
        if (puVar3 == puVar9) {
          FUN_1806e8e00(plVar17,lVar11,puVar10);
        }
        else if (puVar3 != puVar10) {
          FUN_180577f30(puVar3,puVar10,0,0xffffffffffffffff);
        }
        puVar10 = (undefined1 *)*plVar18;
        if (puVar10 == puVar9) {
          FUN_1806e8e00(plVar18,lVar12,&uStack_b8);
        }
        else if (puVar10 != &uStack_b8) {
          FUN_180577f30(puVar10,&uStack_b8,0,0xffffffffffffffff);
        }
        if (0xf < uStack_a0) {
          func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
        }
      }
      break;
    case 9:
      lVar11 = func_0x0001806e92d0(param_1,param_3);
      lVar12 = func_0x0001806e92d0(param_1,param_2);
      if (lVar12 == lVar11) {
        puVar13 = (undefined8 *)func_0x0001806e6830(param_1,param_3,param_4);
        puVar14 = (undefined8 *)func_0x0001806e6830(param_1,param_2,param_4);
        uVar6 = *puVar14;
        *puVar14 = *puVar13;
        *puVar13 = uVar6;
      }
      else {
        plVar15 = (longlong *)func_0x0001806e6830(param_1,param_2,param_4);
        plVar16 = (longlong *)func_0x0001806e6830(param_1,param_3,param_4);
        plVar17 = (longlong *)*plVar15;
        plVar18 = (longlong *)*plVar16;
        if (plVar17 == (longlong *)0x0) {
          if (plVar18 == (longlong *)0x0) break;
        }
        else {
          if (plVar18 != (longlong *)0x0) {
            plVar17 = (longlong *)(**(code **)(*plVar17 + 0xa8))();
            (**(code **)(*plVar17 + 0x60))(plVar17,*plVar15,*plVar16);
            break;
          }
          if (plVar17 != (longlong *)0x0) {
            lVar11 = *plVar17;
            uVar6 = (**(code **)(*param_3 + 0x20))(param_3);
            plVar17 = (longlong *)(**(code **)(lVar11 + 0x10))(*plVar15,uVar6);
            *plVar16 = (longlong)plVar17;
            (**(code **)(*plVar17 + 0x80))(plVar17,*plVar15);
            (**(code **)(*param_1 + 0x30))(param_1,param_2,param_4);
            break;
          }
        }
        lVar11 = *plVar18;
        uVar6 = (**(code **)(*param_2 + 0x20))(param_2);
        plVar17 = (longlong *)(**(code **)(lVar11 + 0x10))(*plVar16,uVar6);
        *plVar15 = (longlong)plVar17;
        (**(code **)(*plVar17 + 0x80))(plVar17,*plVar16);
        (**(code **)(*param_1 + 0x30))(param_1,param_3,param_4);
      }
      break;
    default:
      auStack_c8[0] = 0;
      uVar6 = func_0x0001806e5510(auStack_80,3,&UNK_1807685a0,0x1fc);
      uVar2 = *(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(param_4 + 0x3c) * 4);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180768760);
      uVar6 = FUN_1806e5670(uVar6,uVar2);
      func_0x0001806e5630(auStack_c8,uVar6);
      puVar9 = auStack_80;
      goto code_r0x0001806ee740;
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

