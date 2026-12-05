
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019c8f0(longlong *param_1,longlong *param_2,longlong *param_3,longlong param_4)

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
  undefined1 local_c8 [8];
  undefined8 local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_80 [56];
  ulonglong local_48;
  
  local_c0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  if (*(int *)(param_4 + 0x40) == 3) {
    switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) + -1) {
    case 0:
    case 7:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c110(uVar5,uVar6);
      break;
    case 1:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c550(uVar5,uVar6);
      break;
    case 2:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c220(uVar5,uVar6);
      break;
    case 3:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c660(uVar5,uVar6);
      break;
    case 4:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c440(uVar5,uVar6);
      break;
    case 5:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c330(uVar5,uVar6);
      break;
    case 6:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_18016c770(uVar5,uVar6);
      break;
    case 8:
      uVar6 = FUN_180194e30(param_1,param_3,param_4);
      uVar5 = FUN_180194e30(param_1,param_2,param_4);
      FUN_1801954a0(uVar5,uVar6);
      break;
    case 9:
      cVar4 = FUN_180191e60(param_4);
      if (cVar4 == '\0') {
        uVar6 = FUN_180194e30(param_1,param_3,param_4);
        uVar5 = FUN_180194e30(param_1,param_2,param_4);
        FUN_1801954f0(uVar5,uVar6);
      }
      else {
        uVar6 = FUN_180194e30(param_1,param_3,param_4);
        uVar6 = FUN_1801ab400(uVar6);
        uVar5 = FUN_180194e30(param_1,param_2,param_4);
        uVar5 = FUN_1801ab400(uVar5);
        FUN_1801954f0(uVar5,uVar6);
      }
      break;
    default:
      local_c8[0] = 0;
      uVar6 = FUN_180193b80(&local_b8,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x1b7);
      uVar2 = *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4);
      uVar6 = FUN_180193d70(uVar6,"Unimplemented type: ");
      uVar6 = FUN_180193ce0(uVar6,uVar2);
      FUN_180193ca0(local_c8,uVar6);
      puVar9 = &local_b8;
LAB_18019cf70:
      FUN_180193c40(puVar9);
    }
  }
  else {
    switch(*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4) + -1) {
    case 0:
    case 7:
      puVar7 = (undefined4 *)FUN_180194e30(param_1,param_3,param_4);
      puVar8 = (undefined4 *)FUN_180194e30(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 1:
      puVar13 = (undefined8 *)FUN_180194e30(param_1,param_3,param_4);
      puVar14 = (undefined8 *)FUN_180194e30(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 2:
      puVar7 = (undefined4 *)FUN_180194e30(param_1,param_3,param_4);
      puVar8 = (undefined4 *)FUN_180194e30(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 3:
      puVar13 = (undefined8 *)FUN_180194e30(param_1,param_3,param_4);
      puVar14 = (undefined8 *)FUN_180194e30(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 4:
      puVar13 = (undefined8 *)FUN_180194e30(param_1,param_3,param_4);
      puVar14 = (undefined8 *)FUN_180194e30(param_1,param_2,param_4);
      uVar6 = *puVar14;
      *puVar14 = *puVar13;
      *puVar13 = uVar6;
      break;
    case 5:
      puVar7 = (undefined4 *)FUN_180194e30(param_1,param_3,param_4);
      puVar8 = (undefined4 *)FUN_180194e30(param_1,param_2,param_4);
      uVar2 = *puVar8;
      *puVar8 = *puVar7;
      *puVar7 = uVar2;
      break;
    case 6:
      puVar9 = (undefined1 *)FUN_180194e30(param_1,param_3,param_4);
      puVar10 = (undefined1 *)FUN_180194e30(param_1,param_2,param_4);
      uVar1 = *puVar10;
      *puVar10 = *puVar9;
      *puVar9 = uVar1;
      break;
    case 8:
      lVar11 = FUN_180197b00(param_1);
      lVar12 = FUN_180197b00(param_1,param_3);
      plVar17 = (longlong *)FUN_180194e30(param_1,param_2,param_4);
      plVar18 = (longlong *)FUN_180194e30(param_1,param_3,param_4);
      if (lVar11 == lVar12) {
        lVar11 = *plVar17;
        *plVar17 = *plVar18;
        *plVar18 = lVar11;
      }
      else {
        plVar15 = (longlong *)FUN_1801949f0(param_1,param_4);
        puVar9 = (undefined1 *)*plVar15;
        local_a0 = 0xf;
        local_a8 = 0;
        local_b8 = 0;
        FUN_180006470(&local_b8,*plVar17,0,0xffffffffffffffff);
        puVar10 = (undefined1 *)*plVar18;
        puVar3 = (undefined1 *)*plVar17;
        if (puVar3 == puVar9) {
          FUN_180197630(plVar17,lVar11,puVar10);
        }
        else if (puVar3 != puVar10) {
          FUN_180006470(puVar3,puVar10,0,0xffffffffffffffff);
        }
        puVar10 = (undefined1 *)*plVar18;
        if (puVar10 == puVar9) {
          FUN_180197630(plVar18,lVar12,&local_b8);
        }
        else if (puVar10 != &local_b8) {
          FUN_180006470(puVar10,&local_b8,0,0xffffffffffffffff);
        }
        if (0xf < local_a0) {
          operator_delete((void *)CONCAT71(uStack_b7,local_b8));
        }
      }
      break;
    case 9:
      lVar11 = FUN_180197b00(param_1,param_3);
      lVar12 = FUN_180197b00(param_1,param_2);
      if (lVar12 == lVar11) {
        puVar13 = (undefined8 *)FUN_180194e30(param_1,param_3,param_4);
        puVar14 = (undefined8 *)FUN_180194e30(param_1,param_2,param_4);
        uVar6 = *puVar14;
        *puVar14 = *puVar13;
        *puVar13 = uVar6;
      }
      else {
        plVar15 = (longlong *)FUN_180194e30(param_1,param_2,param_4);
        plVar16 = (longlong *)FUN_180194e30(param_1,param_3,param_4);
        plVar17 = (longlong *)*plVar15;
        plVar18 = (longlong *)*plVar16;
        if (plVar17 == (longlong *)0x0) {
          if (plVar18 == (longlong *)0x0) {
            return;
          }
        }
        else {
          if (plVar18 != (longlong *)0x0) {
            plVar17 = (longlong *)(**(code **)(*plVar17 + 0xa8))();
            (**(code **)(*plVar17 + 0x60))(plVar17,*plVar15,*plVar16);
            return;
          }
          if (plVar17 != (longlong *)0x0) {
            lVar11 = *plVar17;
            uVar6 = (**(code **)(*param_3 + 0x20))(param_3);
            plVar17 = (longlong *)(**(code **)(lVar11 + 0x10))(*plVar15,uVar6);
            *plVar16 = (longlong)plVar17;
            (**(code **)(*plVar17 + 0x80))(plVar17,*plVar15);
            (**(code **)(*param_1 + 0x30))(param_1,param_2,param_4);
            return;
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
      local_c8[0] = 0;
      uVar6 = FUN_180193b80(local_80,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x1fc);
      uVar2 = *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4);
      uVar6 = FUN_180193d70(uVar6,"Unimplemented type: ");
      uVar6 = FUN_180193ce0(uVar6,uVar2);
      FUN_180193ca0(local_c8,uVar6);
      puVar9 = local_80;
      goto LAB_18019cf70;
    }
  }
  return;
}

