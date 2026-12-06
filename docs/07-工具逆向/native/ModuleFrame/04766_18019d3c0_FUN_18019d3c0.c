
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019d3c0(longlong *param_1,longlong param_2,longlong param_3,longlong param_4)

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
  undefined1 local_148;
  undefined1 local_147 [7];
  undefined8 local_140;
  longlong local_138;
  int local_130;
  undefined8 local_128;
  undefined1 local_120;
  undefined7 uStack_11f;
  undefined8 local_110;
  ulonglong local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  undefined1 local_c0 [56];
  undefined1 local_88 [56];
  ulonglong local_50;
  
  local_128 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_168;
  lVar9 = (longlong)(int)((param_4 - *(longlong *)(*(longlong *)(param_4 + 0x10) + 0x40)) / 0x30);
  local_130 = *(int *)(param_2 + *(int *)((longlong)param_1 + 0x2c) + lVar9 * 4);
  iVar1 = *(int *)(param_3 + *(int *)((longlong)param_1 + 0x2c) + lVar9 * 4);
  lVar6 = 0;
  lVar10 = 0;
  local_108 = 0xf;
  local_110 = 0;
  local_120 = 0;
  lVar9 = lVar6;
  local_138 = param_4;
  if (local_130 != 0) {
    lVar9 = FUN_180183840(param_1[1]);
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
    case 8:
      puVar4 = (undefined4 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = CONCAT44(local_140._4_4_,*puVar4);
      break;
    case 2:
      puVar5 = (undefined8 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 3:
      puVar4 = (undefined4 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = CONCAT44(local_140._4_4_,*puVar4);
      lVar6 = lVar10;
      break;
    case 4:
      puVar5 = (undefined8 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 5:
      puVar5 = (undefined8 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = *puVar5;
      lVar6 = lVar10;
      break;
    case 6:
      puVar4 = (undefined4 *)FUN_180194b60(param_1,param_2,lVar9);
      local_140 = CONCAT44(local_140._4_4_,*puVar4);
      lVar6 = lVar10;
      break;
    case 7:
      puVar7 = (undefined1 *)FUN_180194b60(param_1,param_2,lVar9);
      local_147[0] = *puVar7;
      lVar6 = lVar10;
      break;
    case 9:
      puVar7 = (undefined1 *)(**(code **)(*param_1 + 0xb8))(param_1,&local_100,param_2,lVar9);
      if (&local_120 != puVar7) {
        if (0xf < local_108) {
          operator_delete((void *)CONCAT71(uStack_11f,local_120));
        }
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
        FUN_18001f540(&local_120,puVar7);
      }
      if (0xf < local_e8) {
        operator_delete((void *)CONCAT71(uStack_ff,local_100));
      }
      local_e8 = 0xf;
      local_f0 = 0;
      local_100 = 0;
      break;
    case 10:
      lVar6 = (**(code **)(*param_1 + 0x140))(param_1,param_2,lVar9,0);
      break;
    default:
      local_147[0] = 0;
      uVar8 = FUN_180193b80(local_88,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x230);
      uVar2 = *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
      uVar8 = FUN_180193d70(uVar8,"Unimplemented type: ");
      uVar8 = FUN_180193ce0(uVar8,uVar2);
      FUN_180193ca0(local_147,uVar8);
      FUN_180193c40(local_88);
    }
  }
  if (iVar1 == 0) {
    (**(code **)(*param_1 + 0x40))(param_1,param_2,local_138);
  }
  else {
    lVar10 = FUN_180183840(param_1[1],iVar1);
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4)) {
    case 1:
    case 8:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_180194f50(param_1,param_2,lVar10,uVar8);
      break;
    case 2:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_1801950c0(param_1,param_2,lVar10,uVar8);
      break;
    case 3:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_180194f50(param_1,param_2,lVar10,uVar8);
      break;
    case 4:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_1801950c0(param_1,param_2,lVar10,uVar8);
      break;
    case 5:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_1801950c0(param_1,param_2,lVar10,uVar8);
      break;
    case 6:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_180194f50(param_1,param_2,lVar10,uVar8);
      break;
    case 7:
      uVar8 = FUN_180194b60(param_1,param_3,lVar10);
      FUN_180195230(param_1,param_2,lVar10,uVar8);
      break;
    case 9:
      uVar8 = (**(code **)(*param_1 + 0xb8))(param_1,local_e0,param_3,lVar10);
      (**(code **)(*param_1 + 0x118))(param_1,param_2,lVar10,uVar8);
      if (0xf < local_c8) {
        operator_delete(local_e0[0]);
      }
      break;
    case 10:
      lVar3 = *param_1;
      uVar8 = (**(code **)(lVar3 + 0x140))(param_1,param_3,lVar10,0);
      (**(code **)(lVar3 + 0x138))(param_1,param_2,uVar8,lVar10);
      break;
    default:
      local_148 = 0;
      uVar8 = FUN_180193b80(local_c0,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x252);
      uVar2 = *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4);
      uVar8 = FUN_180193d70(uVar8,"Unimplemented type: ");
      uVar8 = FUN_180193ce0(uVar8,uVar2);
      FUN_180193ca0(&local_148,uVar8);
      FUN_180193c40(local_c0);
    }
  }
  if (local_130 == 0) {
    (**(code **)(*param_1 + 0x40))(param_1,param_3,local_138);
  }
  else {
    switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4)) {
    case 1:
    case 8:
      FUN_180194f50(param_1,param_3,lVar9,&local_140);
      break;
    case 2:
      FUN_1801950c0(param_1,param_3,lVar9,&local_140);
      break;
    case 3:
      FUN_180194f50(param_1,param_3,lVar9,&local_140);
      break;
    case 4:
      FUN_1801950c0(param_1,param_3,lVar9,&local_140);
      break;
    case 5:
      FUN_1801950c0(param_1,param_3,lVar9,&local_140);
      break;
    case 6:
      FUN_180194f50(param_1,param_3,lVar9,&local_140);
      break;
    case 7:
      FUN_180195230(param_1,param_3,lVar9,local_147);
      break;
    case 9:
      (**(code **)(*param_1 + 0x118))(param_1,param_3,lVar9,&local_120);
      break;
    case 10:
      (**(code **)(*param_1 + 0x138))(param_1,param_3,lVar6,lVar9);
      break;
    default:
      local_148 = 0;
      uVar8 = FUN_180193b80(local_c0,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x272);
      uVar2 = *(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(lVar9 + 0x3c) * 4);
      uVar8 = FUN_180193d70(uVar8,"Unimplemented type: ");
      uVar8 = FUN_180193ce0(uVar8,uVar2);
      FUN_180193ca0(&local_148,uVar8);
      FUN_180193c40(local_c0);
    }
  }
  if (0xf < local_108) {
    operator_delete((void *)CONCAT71(uStack_11f,local_120));
  }
  return;
}

