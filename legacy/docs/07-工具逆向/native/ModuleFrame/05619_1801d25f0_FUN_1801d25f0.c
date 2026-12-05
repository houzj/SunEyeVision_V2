
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d25f0(longlong param_1,longlong *param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined1 auStack_1f8 [32];
  undefined4 local_1d8;
  undefined1 local_1d0;
  undefined1 local_1c8 [8];
  undefined8 *local_1c0;
  ulonglong local_1b8;
  undefined8 local_1b0;
  undefined8 local_1a8;
  undefined8 local_1a0;
  undefined8 *local_198 [2];
  undefined1 local_188 [40];
  undefined1 local_160;
  undefined7 uStack_15f;
  undefined8 local_150;
  ulonglong local_148;
  undefined8 *****local_140 [2];
  undefined8 local_130;
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined *local_e0;
  undefined8 local_d8;
  undefined *local_a8;
  undefined8 local_a0;
  undefined8 *****local_78;
  undefined8 local_70;
  ulonglong local_48;
  
  local_1a0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  uVar2 = FUN_1801e3660(param_2,&local_1a8,&local_1b8);
  if ((char)uVar2 == '\0') {
    return uVar2;
  }
  plVar3 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  (**(code **)(*plVar3 + 0xb8))(plVar3,local_140,param_2,local_1a8);
  local_148 = 0xf;
  local_150 = 0;
  local_160 = 0;
  cVar1 = FUN_1801e3730(local_140,&local_160);
  if (cVar1 != '\0') {
    plVar4 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_198);
    lVar5 = FUN_180183b10(*(undefined8 *)(*(longlong *)(*plVar4 + 0x10) + 0x10),&local_160);
    if (lVar5 != 0) {
      FUN_1801c8dc0(local_188);
      plVar4 = (longlong *)FUN_1801c9990(local_188,lVar5);
      puVar6 = (undefined8 *)(**(code **)(*plVar4 + 0x18))(plVar4);
      local_198[0] = puVar6;
      (**(code **)(*plVar3 + 0xb8))(plVar3,&local_100,param_2,local_1b8);
      cVar1 = FUN_1801a4800(puVar6,&local_100);
      if (cVar1 == '\0') {
        local_1c8[0] = 0;
        uVar2 = FUN_180193b80(&local_e0,1,
                              "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc"
                              ,0x629);
        uVar2 = FUN_180193cb0(uVar2,local_140);
        uVar2 = FUN_180193d70(uVar2,": failed to parse contents");
        FUN_180193ca0(local_1c8,uVar2);
        FUN_180193c40(&local_e0);
        uVar2 = 0;
      }
      else {
        local_a8 = &DAT_18020cb94;
        local_a0 = 1;
        local_78 = local_140;
        if (0xf < local_128) {
          local_78 = local_140[0];
        }
        local_70 = local_130;
        local_e0 = &DAT_18022ed60;
        local_d8 = 1;
        puVar7 = (undefined8 *)FUN_1801aff90(local_120,&local_e0,&local_78,&local_a8);
        puVar9 = puVar7 + 2;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        FUN_1801d24c0(param_3,puVar7,*puVar9);
        if (0xf < local_108) {
          operator_delete(local_120[0]);
        }
        local_1b0 = *(undefined8 *)(param_1 + 0x18);
        puVar9 = *(undefined8 **)(param_1 + 0x20);
        cVar1 = *(char *)((longlong)puVar9[1] + 0x19);
        local_1c0 = puVar9;
        puVar7 = (undefined8 *)puVar9[1];
        while (cVar1 == '\0') {
          if ((ulonglong)puVar7[4] < local_1b8) {
            puVar8 = (undefined8 *)puVar7[2];
            puVar7 = local_1c0;
          }
          else {
            puVar8 = (undefined8 *)*puVar7;
          }
          local_1c0 = puVar7;
          puVar7 = puVar8;
          cVar1 = *(char *)((longlong)puVar8 + 0x19);
        }
        if ((local_1c0 == puVar9) || (local_1b8 < (ulonglong)local_1c0[4])) {
          local_1c0 = puVar9;
        }
        if (local_1c0 == puVar9) {
          puVar9 = &local_1b0;
        }
        else {
          puVar9 = local_1c0 + 5;
        }
        plVar3 = (longlong *)*puVar9;
        local_1d0 = *(undefined1 *)(param_1 + 4);
        local_1d8 = 0;
        puVar7 = (undefined8 *)(**(code **)(*plVar3 + 0x60))(plVar3,local_120,param_2,0xffffffff);
        puVar9 = puVar7 + 2;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        FUN_1801d24c0(param_3,puVar7,*puVar9);
        if (0xf < local_108) {
          operator_delete(local_120[0]);
        }
        FUN_18001f5e0(param_3 + 0x18,&DAT_18020cc30,2);
        FUN_1801d22f0(param_1,puVar6,param_3);
        FUN_1801d2090(param_3);
        local_1d0 = *(undefined1 *)(param_1 + 4);
        local_1d8 = 0;
        puVar7 = (undefined8 *)(**(code **)(*plVar3 + 0x68))(plVar3,local_120,param_2,0xffffffff);
        puVar9 = puVar7 + 2;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        FUN_1801d24c0(param_3,puVar7,*puVar9);
        if (0xf < local_108) {
          operator_delete(local_120[0]);
        }
        uVar2 = 1;
      }
      if (0xf < local_e8) {
        operator_delete((void *)CONCAT71(uStack_ff,local_100));
      }
      local_e8 = 0xf;
      local_f0 = 0;
      local_100 = 0;
      if (puVar6 != (undefined8 *)0x0) {
        (**(code **)*puVar6)(puVar6,1);
      }
      FUN_1801c9280(local_188);
      goto LAB_1801d29d5;
    }
    local_1c8[0] = 0;
    uVar2 = FUN_180193b80(&local_e0,1,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                          0x621);
    uVar2 = FUN_180193d70(uVar2,"Proto type ");
    uVar2 = FUN_180193cb0(uVar2,local_140);
    uVar2 = FUN_180193d70(uVar2," not found");
    FUN_180193ca0(local_1c8,uVar2);
    FUN_180193c40(&local_e0);
  }
  uVar2 = 0;
LAB_1801d29d5:
  if (0xf < local_148) {
    operator_delete((void *)CONCAT71(uStack_15f,local_160));
  }
  local_148 = 0xf;
  local_150 = 0;
  local_160 = 0;
  if (0xf < local_128) {
    operator_delete(local_140[0]);
  }
  return uVar2;
}

