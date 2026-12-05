
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

bool FUN_180185520(undefined8 *param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  char cVar4;
  char cVar5;
  longlong *plVar6;
  undefined8 uVar7;
  uint uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  uint uVar11;
  bool bVar12;
  undefined1 auStack_138 [32];
  undefined8 local_118;
  undefined1 local_108 [16];
  uint local_f8;
  undefined4 uStack_f4;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  longlong local_e8;
  undefined8 local_e0;
  char local_d8;
  undefined7 uStack_d7;
  undefined8 local_c8;
  ulonglong local_c0;
  void *local_b8;
  char *local_b0;
  ulonglong local_a0;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  ulonglong local_48;
  
  local_e0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  uVar10 = 0;
  local_f8 = 0;
  plVar1 = *(longlong **)(param_2 + 0x48);
  plVar2 = *(longlong **)(param_2 + 0x40);
  param_1[1] = param_2;
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = '\0';
  local_e8 = param_2;
  FUN_180006300(&local_d8,"uninterpreted_option",0x14);
  plVar6 = (longlong *)(**(code **)(*plVar1 + 0xb0))(plVar1,&local_80);
  local_b8 = (void *)*plVar6;
  plVar6 = *(longlong **)(*(longlong *)((longlong)local_b8 + 0x10) + 0x98);
  local_b0 = &local_d8;
  if (0xf < local_c0) {
    local_b0 = (char *)CONCAT71(uStack_d7,local_d8);
  }
  FUN_180191fd0(plVar6,&local_f8,&local_b8);
  lVar3 = CONCAT44(uStack_f4,local_f8);
  uVar11 = _DAT_1802b1588;
  uStack_f4 = uRam00000001802b158c;
  uStack_f0 = uRam00000001802b1590;
  uStack_ec = uRam00000001802b1594;
  if ((lVar3 != *plVar6) && ((uint *)(lVar3 + 0x20) != (uint *)0x0)) {
    uVar11 = *(uint *)(lVar3 + 0x20);
    uStack_f4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_f0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ec = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (uVar11 == 2) {
    local_f8 = 2;
  }
  else {
    local_f8 = _DAT_1802b1588;
    uStack_f4 = uRam00000001802b158c;
    uStack_f0 = uRam00000001802b1590;
    uStack_ec = uRam00000001802b1594;
  }
  if ((local_f8 == 0) ||
     (uVar9 = CONCAT44(uStack_ec,uStack_f0), *(char *)(CONCAT44(uStack_ec,uStack_f0) + 0x44) != '\0'
     )) {
    uVar9 = uVar10;
  }
  if (0xf < local_c0) {
    operator_delete((void *)CONCAT71(uStack_d7,local_d8));
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = '\0';
  bVar12 = uVar9 == 0;
  if (bVar12) {
    local_108[0] = 0;
    uVar7 = FUN_180193b80(&local_b8,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x15b4);
    local_f8 = 1;
    uVar7 = FUN_180193d70(uVar7,"CHECK failed: uninterpreted_options_field != NULL: ");
    uVar7 = FUN_180193d70(uVar7,"No field named \"uninterpreted_option\" in the Options proto.");
    FUN_180193ca0(local_108,uVar7);
  }
  uVar11 = (uint)bVar12;
  if (bVar12) {
    uVar11 = 0;
    FUN_180193c40(&local_b8);
  }
  plVar6 = (longlong *)(**(code **)(*plVar1 + 0xa8))(plVar1);
  (**(code **)(*plVar6 + 0x30))(plVar6,plVar1,uVar9);
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = '\0';
  FUN_180006300(&local_d8,"uninterpreted_option",0x14);
  plVar6 = (longlong *)(**(code **)(*plVar2 + 0xb0))(plVar2,&local_80);
  local_b8 = (void *)*plVar6;
  plVar6 = *(longlong **)(*(longlong *)((longlong)local_b8 + 0x10) + 0x98);
  local_b0 = &local_d8;
  if (0xf < local_c0) {
    local_b0 = (char *)CONCAT71(uStack_d7,local_d8);
  }
  FUN_180191fd0(plVar6,&local_f8,&local_b8);
  lVar3 = CONCAT44(uStack_f4,local_f8);
  uVar8 = _DAT_1802b1588;
  uStack_f4 = uRam00000001802b158c;
  uStack_f0 = uRam00000001802b1590;
  uStack_ec = uRam00000001802b1594;
  if ((lVar3 != *plVar6) && ((uint *)(lVar3 + 0x20) != (uint *)0x0)) {
    uVar8 = *(uint *)(lVar3 + 0x20);
    uStack_f4 = *(undefined4 *)(lVar3 + 0x24);
    uStack_f0 = *(undefined4 *)(lVar3 + 0x28);
    uStack_ec = *(undefined4 *)(lVar3 + 0x2c);
  }
  if (uVar8 == 2) {
    local_f8 = 2;
  }
  else {
    local_f8 = _DAT_1802b1588;
    uStack_f4 = uRam00000001802b158c;
    uStack_f0 = uRam00000001802b1590;
    uStack_ec = uRam00000001802b1594;
  }
  if ((local_f8 == 0) ||
     (uVar9 = CONCAT44(uStack_ec,uStack_f0), *(char *)(CONCAT44(uStack_ec,uStack_f0) + 0x44) != '\0'
     )) {
    uVar9 = uVar10;
  }
  if (0xf < local_c0) {
    operator_delete((void *)CONCAT71(uStack_d7,local_d8));
  }
  local_c0 = 0xf;
  local_c8 = 0;
  local_d8 = '\0';
  if (uVar9 == 0) {
    local_108[0] = 0;
    uVar7 = FUN_180193b80(&local_b8,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x15bc);
    uVar11 = uVar11 | 2;
    local_f8 = uVar11;
    uVar7 = FUN_180193d70(uVar7,"CHECK failed: original_uninterpreted_options_field != NULL: ");
    uVar7 = FUN_180193d70(uVar7,"No field named \"uninterpreted_option\" in the Options proto.");
    FUN_180193ca0(local_108,uVar7);
  }
  if ((uVar11 & 2) != 0) {
    uVar11 = uVar11 & 0xfffffffd;
    FUN_180193c40(&local_b8);
  }
  plVar6 = (longlong *)(**(code **)(*plVar2 + 0xa8))(plVar2);
  local_f8 = (**(code **)(*plVar6 + 0x28))(plVar6,plVar2,uVar9);
  if (0 < (int)local_f8) {
    do {
      plVar6 = (longlong *)(**(code **)(*plVar2 + 0xa8))(plVar2);
      uVar7 = (**(code **)(*plVar6 + 0x198))(plVar6,plVar2,uVar9,uVar10);
      param_1[2] = uVar7;
      cVar4 = FUN_180185a50(param_1,plVar1);
      if (cVar4 == '\0') {
        uVar10 = 1;
        goto LAB_180185883;
      }
      uVar8 = (int)uVar10 + 1;
      uVar10 = (ulonglong)uVar8;
    } while ((int)uVar8 < (int)local_f8);
    uVar10 = 0;
  }
LAB_180185883:
  param_1[2] = 0;
  param_1[1] = 0;
  cVar4 = (char)uVar10;
  if (cVar4 == '\0') {
    local_c0 = 0xf;
    local_c8 = 0;
    local_d8 = cVar4;
    cVar5 = FUN_1801a3f30(plVar1,&local_d8);
    if (cVar5 == '\0') {
      local_108[0] = 0;
      uVar7 = FUN_180193b80(&local_80,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                            0x15d9);
      uVar11 = uVar11 | 4;
      local_f8 = uVar11;
      uVar7 = FUN_180193d70(uVar7,"CHECK failed: options->AppendPartialToString(&buf): ");
      uVar7 = FUN_180193d70(uVar7,"Protocol message could not be serialized.");
      FUN_180193ca0(local_108,uVar7);
    }
    if ((uVar11 & 4) != 0) {
      uVar11 = uVar11 & 0xfffffffb;
      FUN_180193c40(&local_80);
    }
    cVar5 = FUN_1801a4820(plVar1,&local_d8);
    if (cVar5 == '\0') {
      local_108[0] = 0;
      uVar7 = FUN_180193b80(&local_80,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                            0x15db);
      uVar11 = uVar11 | 8;
      local_f8 = uVar11;
      uVar7 = FUN_180193d70(uVar7,"CHECK failed: options->ParsePartialFromString(buf): ");
      uVar7 = FUN_180193d70(uVar7,"Protocol message serialized itself in invalid fashion.");
      FUN_180193ca0(local_108,uVar7);
    }
    if ((uVar11 & 8) != 0) {
      FUN_180193c40(&local_80);
    }
    cVar5 = (**(code **)(*plVar1 + 0x38))(plVar1);
    if (cVar5 == '\0') {
      uVar7 = (**(code **)(*plVar1 + 0x40))(plVar1,&local_b8);
      local_118 = FUN_180150750(&local_80,
                                "Options could not be fully parsed using the proto descriptors compiled into this binary. Missing required fields: "
                                ,uVar7);
      FUN_180177aa0(*param_1,local_e8 + 0x20,plVar2,9);
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      local_68 = 0xf;
      local_70 = 0;
      local_80 = 0;
      if (0xf < local_a0) {
        operator_delete(local_b8);
      }
    }
    if (0xf < local_c0) {
      operator_delete((void *)CONCAT71(uStack_d7,local_d8));
    }
  }
  return cVar4 == '\0';
}

