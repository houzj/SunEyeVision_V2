
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a3460(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  int iVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  uint uVar10;
  int iVar11;
  bool bVar12;
  undefined4 uVar13;
  undefined1 auStack_128 [32];
  int local_108;
  undefined1 local_f8 [4];
  int local_f4;
  uint local_f0;
  longlong *local_e8;
  void *local_e0;
  longlong lStack_d8;
  undefined8 local_d0;
  longlong local_c8 [2];
  undefined8 local_b8;
  void *local_b0 [3];
  ulonglong local_98;
  undefined1 local_78 [56];
  ulonglong local_40;
  
  local_b8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_f0 = 0;
  bVar12 = param_1 == param_2;
  local_e8 = param_2;
  if (bVar12) {
    local_f8[0] = 0;
    uVar4 = FUN_180193b80(local_b0,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\reflection_ops.cc",
                          0x37);
    local_f0 = 1;
    uVar4 = FUN_180193d70(uVar4,"CHECK failed: (&from) != (to): ");
    FUN_180193ca0(local_f8,uVar4);
  }
  uVar10 = (uint)bVar12;
  if (bVar12) {
    uVar10 = 0;
    FUN_180193c40(local_b0);
  }
  plVar5 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,local_c8);
  lVar1 = *plVar5;
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_b0);
  if (*plVar5 != lVar1) {
    local_f8[0] = 0;
    uVar6 = FUN_180193b80(local_78,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\reflection_ops.cc",
                          0x3a);
    uVar10 = uVar10 | 2;
    local_f0 = uVar10;
    plVar5 = (longlong *)(**(code **)(*local_e8 + 0xb0))(local_e8,local_b0);
    uVar4 = *(undefined8 *)(*plVar5 + 8);
    uVar7 = *(undefined8 *)(lVar1 + 8);
    uVar6 = FUN_180193d70(uVar6,"CHECK failed: (to->GetDescriptor()) == (descriptor): ");
    uVar6 = FUN_180193d70(uVar6,"Tried to merge messages of different types ");
    uVar6 = FUN_180193d70(uVar6,"(merge ");
    uVar7 = FUN_180193cb0(uVar6,uVar7);
    uVar7 = FUN_180193d70(uVar7,&DAT_180239998);
    uVar4 = FUN_180193cb0(uVar7,uVar4);
    uVar4 = FUN_180193d70(uVar4,&DAT_18020ca90);
    FUN_180193ca0(local_f8,uVar4);
    param_2 = local_e8;
  }
  if ((uVar10 & 2) != 0) {
    FUN_180193c40(local_78);
  }
  plVar5 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  plVar8 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  local_e0 = (void *)0x0;
  lStack_d8 = 0;
  local_d0 = 0;
  (**(code **)(*plVar5 + 0x78))(plVar5,param_1,&local_e0);
  local_f0 = 0;
  if (lStack_d8 - (longlong)local_e0 >> 3 != 0) {
    local_c8[0] = 0;
    do {
      uVar10 = local_f0;
      lVar1 = *(longlong *)(local_c8[0] + (longlong)local_e0);
      if (*(int *)(lVar1 + 0x40) == 3) {
        local_f4 = (**(code **)(*plVar5 + 0x28))(plVar5,param_1,lVar1);
        iVar11 = 0;
        uVar10 = local_f0;
        iVar3 = local_f4;
        if (0 < local_f4) {
          do {
            switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
            case 1:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x148))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x200))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 2:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x150))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x208))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 3:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x158))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x210))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 4:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x160))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x218))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 5:
              lVar2 = *plVar8;
              uVar13 = (**(code **)(*plVar5 + 0x170))(plVar5,param_1,lVar1);
              (**(code **)(lVar2 + 0x228))(plVar8,param_2,lVar1,uVar13);
              iVar3 = local_f4;
              break;
            case 6:
              lVar2 = *plVar8;
              uVar13 = (**(code **)(*plVar5 + 0x168))(plVar5,param_1,lVar1);
              (**(code **)(lVar2 + 0x220))(plVar8,param_2,lVar1,uVar13);
              iVar3 = local_f4;
              break;
            case 7:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x178))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x230))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 8:
              lVar2 = *plVar8;
              (**(code **)(*plVar5 + 0x188))(plVar5,param_1,lVar1,iVar11);
              (**(code **)(lVar2 + 0x240))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              break;
            case 9:
              local_108 = iVar11;
              (**(code **)(*plVar5 + 0x180))(plVar5,local_b0,param_1,lVar1);
              (**(code **)(*plVar8 + 0x238))(plVar8,param_2,lVar1);
              iVar3 = local_f4;
              if (0xf < local_98) {
                operator_delete(local_b0[0]);
                iVar3 = local_f4;
              }
              break;
            case 10:
              plVar9 = (longlong *)(**(code **)(*plVar8 + 0x250))(plVar8,param_2,lVar1,0);
              lVar2 = *plVar9;
              uVar4 = (**(code **)(*plVar5 + 0x198))(plVar5,param_1,lVar1);
              (**(code **)(lVar2 + 0x88))(plVar9,uVar4);
              param_2 = local_e8;
              iVar3 = local_f4;
            }
            iVar11 = iVar11 + 1;
            uVar10 = local_f0;
          } while (iVar11 < iVar3);
        }
      }
      else {
        switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
        case 1:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0x80))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0xe0))(plVar8,param_2,lVar1);
          break;
        case 2:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0x88))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0xe8))(plVar8,param_2,lVar1);
          break;
        case 3:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0x90))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0xf0))(plVar8,param_2,lVar1);
          break;
        case 4:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0x98))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0xf8))(plVar8,param_2,lVar1);
          break;
        case 5:
          lVar2 = *plVar8;
          uVar13 = (**(code **)(*plVar5 + 0xa8))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0x108))(plVar8,param_2,lVar1,uVar13);
          break;
        case 6:
          lVar2 = *plVar8;
          uVar13 = (**(code **)(*plVar5 + 0xa0))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0x100))(plVar8,param_2,lVar1,uVar13);
          break;
        case 7:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0xb0))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0x110))(plVar8,param_2,lVar1);
          break;
        case 8:
          lVar2 = *plVar8;
          (**(code **)(*plVar5 + 0xc0))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0x120))(plVar8,param_2,lVar1);
          break;
        case 9:
          (**(code **)(*plVar5 + 0xb8))(plVar5,local_b0,param_1,lVar1);
          (**(code **)(*plVar8 + 0x118))(plVar8,param_2,lVar1);
          if (0xf < local_98) {
            operator_delete(local_b0[0]);
          }
          break;
        case 10:
          plVar9 = (longlong *)(**(code **)(*plVar8 + 0x130))(plVar8,param_2,lVar1,0);
          lVar2 = *plVar9;
          uVar4 = (**(code **)(*plVar5 + 0xd0))(plVar5,param_1,lVar1);
          (**(code **)(lVar2 + 0x88))(plVar9,uVar4);
        }
      }
      local_f0 = uVar10 + 1;
      local_c8[0] = local_c8[0] + 8;
      param_2 = local_e8;
    } while ((ulonglong)(longlong)(int)local_f0 < (ulonglong)(lStack_d8 - (longlong)local_e0 >> 3));
  }
  uVar4 = (**(code **)(*plVar5 + 8))(plVar5,param_1);
  uVar7 = (**(code **)(*plVar8 + 0x10))(plVar8,param_2);
  FUN_1801a5460(uVar7,uVar4);
  if (local_e0 != (void *)0x0) {
    operator_delete(local_e0);
  }
  return;
}

