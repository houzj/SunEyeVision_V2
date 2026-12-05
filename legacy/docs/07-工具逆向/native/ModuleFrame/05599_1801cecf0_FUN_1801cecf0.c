
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801cecf0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong extraout_RAX;
  ulonglong extraout_RAX_00;
  longlong *plVar5;
  undefined1 auStack_f8 [32];
  longlong *local_d8;
  undefined8 local_d0;
  undefined1 local_c8 [40];
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_d0 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  lVar2 = FUN_180183b10(param_3);
  if (lVar2 == 0) {
    uVar3 = FUN_18016e4c0(local_60,"Could not find type \"",param_2);
    uVar3 = FUN_18001f730(&local_a0,uVar3,"\" stored in google.protobuf.Any.");
    uVar4 = FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                          uVar3);
    if (0xf < local_88) {
      operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      uVar4 = extraout_RAX;
    }
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    if (0xf < local_48) {
      operator_delete(local_60[0]);
      uVar4 = extraout_RAX_00;
    }
    return uVar4 & 0xffffffffffffff00;
  }
  FUN_1801c8dc0(local_c8);
  plVar5 = (longlong *)FUN_1801c9990(local_c8,lVar2);
  if (plVar5 == (longlong *)0x0) {
    uVar4 = 0;
    goto LAB_1801cef13;
  }
  plVar5 = (longlong *)(**(code **)(*plVar5 + 0x18))(plVar5);
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  local_d8 = plVar5;
  cVar1 = FUN_1801d1670(param_1,&local_80);
  if (cVar1 == '\0') {
LAB_1801ceedc:
    uVar4 = 0;
  }
  else {
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    FUN_180006470(&local_a0,&local_80,0,0xffffffffffffffff);
    cVar1 = FUN_1801d1420(param_1,plVar5,&local_a0);
    if (cVar1 == '\0') goto LAB_1801ceedc;
    if (*(char *)(param_1 + 0xf8) == '\0') {
      cVar1 = (**(code **)(*plVar5 + 0x38))(plVar5);
      if (cVar1 == '\0') {
        uVar3 = FUN_18016e4c0(local_60,"Value of type \"",param_2);
        uVar3 = FUN_18001f730(&local_a0,uVar3,
                              "\" stored in google.protobuf.Any has missing required fields");
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3)
        ;
        if (0xf < local_88) {
          operator_delete((void *)CONCAT71(uStack_9f,local_a0));
        }
        local_88 = 0xf;
        local_90 = 0;
        local_a0 = 0;
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
        goto LAB_1801ceedc;
      }
      FUN_1801a4070(plVar5,param_4);
    }
    else {
      FUN_1801a3f30(plVar5,param_4);
    }
    uVar4 = 1;
  }
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  if (plVar5 != (longlong *)0x0) {
    (**(code **)*plVar5)(plVar5,1);
  }
LAB_1801cef13:
  FUN_1801c9280(local_c8);
  return uVar4;
}

