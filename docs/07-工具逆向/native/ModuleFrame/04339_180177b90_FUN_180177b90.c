
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180177b90(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  longlong lVar3;
  int iVar4;
  undefined1 auStack_e8 [32];
  undefined1 local_c8 [16];
  int local_b8;
  undefined4 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  longlong local_a8;
  undefined1 *local_a0;
  undefined8 local_98;
  undefined1 local_90 [16];
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60 [56];
  ulonglong local_28;
  
  local_98 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_b8 = 0;
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  FUN_180006300(&local_80,"uninterpreted_option",0x14);
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,local_90);
  local_a8 = *plVar1;
  plVar1 = *(longlong **)(*(longlong *)(local_a8 + 0x10) + 0x98);
  local_a0 = &local_80;
  if (0xf < local_68) {
    local_a0 = (undefined1 *)CONCAT71(uStack_7f,local_80);
  }
  FUN_180191fd0(plVar1,&local_b8,&local_a8);
  lVar3 = CONCAT44(uStack_b4,local_b8);
  iVar4 = _DAT_1802b1588;
  uStack_b4 = uRam00000001802b158c;
  uStack_b0 = uRam00000001802b1590;
  uStack_ac = uRam00000001802b1594;
  if ((lVar3 != *plVar1) && ((int *)(lVar3 + 0x20) != (int *)0x0)) {
    iVar4 = *(int *)(lVar3 + 0x20);
    uStack_b4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_b0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ac = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (iVar4 == 2) {
    local_b8 = 2;
  }
  else {
    local_b8 = _DAT_1802b1588;
    uStack_b4 = uRam00000001802b158c;
    uStack_b0 = uRam00000001802b1590;
    uStack_ac = uRam00000001802b1594;
  }
  if ((local_b8 == 0) ||
     (lVar3 = CONCAT44(uStack_ac,uStack_b0), *(char *)(CONCAT44(uStack_ac,uStack_b0) + 0x44) != '\0'
     )) {
    lVar3 = 0;
  }
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  if (lVar3 == 0) {
    local_c8[0] = 0;
    uVar2 = FUN_180193b80(local_60,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x16ac);
    local_b8 = 1;
    uVar2 = FUN_180193d70(uVar2,"CHECK failed: field != NULL: ");
    FUN_180193ca0(local_c8,uVar2);
    FUN_180193c40(local_60);
  }
  plVar1 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  plVar1 = (longlong *)(**(code **)(*plVar1 + 0x250))(plVar1,param_3,lVar3,0);
  (**(code **)(*plVar1 + 0x80))(plVar1,param_2);
  return;
}

