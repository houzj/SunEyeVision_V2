
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a27a0(longlong *param_1,int param_2,longlong param_3)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  longlong *plVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined1 auStack_d8 [32];
  undefined1 local_b8 [4];
  undefined4 local_b4;
  void *local_b0;
  longlong lStack_a8;
  undefined8 local_a0;
  undefined8 local_98;
  undefined1 local_90 [16];
  undefined1 local_80 [56];
  ulonglong local_48;
  
  local_98 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  uVar6 = 0;
  local_b4 = 0;
  plVar4 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,local_90);
  lVar3 = *plVar4;
  plVar4 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
  iVar1 = *(int *)(param_3 + 0x14);
  iVar2 = *(int *)(param_3 + 0x10);
  local_b0 = (void *)0x0;
  lStack_a8 = 0;
  local_a0 = 0;
  (**(code **)(*plVar4 + 0x78))(plVar4,param_1,&local_b0);
  uVar8 = uVar6;
  if (lStack_a8 - (longlong)local_b0 >> 3 != 0) {
    do {
      FUN_1801a1720(*(undefined8 *)(uVar6 + (longlong)local_b0),param_1,param_3);
      uVar7 = (int)uVar8 + 1;
      uVar6 = uVar6 + 8;
      uVar8 = (ulonglong)uVar7;
    } while ((ulonglong)(longlong)(int)uVar7 < (ulonglong)(lStack_a8 - (longlong)local_b0 >> 3));
  }
  if (*(char *)(*(longlong *)(lVar3 + 0x20) + 0x48) == '\0') {
    uVar5 = (**(code **)(*plVar4 + 8))(plVar4,param_1);
    FUN_1801a20a0(uVar5,param_3);
  }
  else {
    uVar5 = (**(code **)(*plVar4 + 8))();
    FUN_1801a2630(uVar5,param_3);
  }
  if (*(int *)(param_3 + 0x14) - *(int *)(param_3 + 0x10) != (iVar1 - iVar2) + param_2) {
    local_b8[0] = 0;
    uVar5 = FUN_180193b80(local_80,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\wire_format.cc",
                          0x329);
    local_b4 = 1;
    uVar5 = FUN_180193d70(uVar5,"CHECK failed: (output->ByteCount()) == (expected_endpoint): ");
    uVar5 = FUN_180193d70(uVar5,
                          ": Protocol message serialized to a size different from what was originally expected.  Perhaps it was modified by another thread during serialization?"
                         );
    FUN_180193ca0(local_b8,uVar5);
    FUN_180193c40(local_80);
  }
  if (local_b0 != (void *)0x0) {
    operator_delete(local_b0);
  }
  return;
}

