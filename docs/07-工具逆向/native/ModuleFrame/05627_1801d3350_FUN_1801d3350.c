
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d3350(longlong param_1,undefined8 param_2,longlong *param_3,ulonglong param_4,
                  undefined8 param_5,undefined8 param_6)

{
  char cVar1;
  longlong *plVar2;
  undefined1 uVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined1 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined1 auStack_288 [32];
  undefined1 *local_268;
  undefined8 *local_258;
  undefined8 local_250;
  undefined8 local_248;
  undefined1 local_240;
  undefined7 uStack_23f;
  undefined8 local_230;
  ulonglong local_228;
  undefined1 local_220;
  undefined7 uStack_21f;
  undefined8 local_210;
  ulonglong local_208;
  undefined1 local_200;
  undefined7 uStack_1ff;
  undefined8 local_1f0;
  ulonglong local_1e8;
  undefined1 local_1e0;
  undefined7 uStack_1df;
  undefined8 local_1d0;
  ulonglong local_1c8;
  undefined1 local_1c0;
  undefined7 uStack_1bf;
  undefined8 local_1b0;
  ulonglong local_1a8;
  undefined1 local_1a0;
  undefined7 uStack_19f;
  undefined8 local_190;
  ulonglong local_188;
  undefined1 local_180;
  undefined7 uStack_17f;
  undefined8 local_170;
  ulonglong local_168;
  void *local_160 [3];
  ulonglong local_148;
  void *local_140 [3];
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_248 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_288;
  local_250 = *(undefined8 *)(param_1 + 0x18);
  puVar8 = *(undefined8 **)(param_1 + 0x20);
  cVar1 = *(char *)((longlong)puVar8[1] + 0x19);
  local_258 = puVar8;
  puVar7 = (undefined8 *)puVar8[1];
  while (cVar1 == '\0') {
    if ((ulonglong)puVar7[4] < param_4) {
      puVar5 = (undefined8 *)puVar7[2];
      puVar7 = local_258;
    }
    else {
      puVar5 = (undefined8 *)*puVar7;
    }
    local_258 = puVar7;
    puVar7 = puVar5;
    cVar1 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_258 == puVar8) || (param_4 < (ulonglong)local_258[4])) {
    local_258 = puVar8;
  }
  puVar7 = &local_250;
  if (local_258 != puVar8) {
    puVar7 = local_258 + 5;
  }
  plVar2 = (longlong *)*puVar7;
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)(param_4 + 0x3c) * 4)) {
  case 1:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x148))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0x80))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x10))(plVar2,local_100,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_e8) {
      operator_delete(local_100[0]);
    }
    break;
  case 2:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x150))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0x88))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x20))(plVar2,local_c0,uVar9);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_a8) {
      operator_delete(local_c0[0]);
    }
    break;
  case 3:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x158))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0x90))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x18))(plVar2,local_160,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_148) {
      operator_delete(local_160[0]);
    }
    break;
  case 4:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x160))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0x98))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x28))(plVar2,local_80,uVar9);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_68) {
      operator_delete(local_80[0]);
    }
    break;
  case 5:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x170))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0xa8))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x38))(plVar2,local_120,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_108) {
      operator_delete(local_120[0]);
    }
    break;
  case 6:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 0x168))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 0xa0))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x30))(plVar2,local_140,uVar4);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_128) {
      operator_delete(local_140[0]);
    }
    break;
  case 7:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar3 = (**(code **)(*param_3 + 0x178))();
    }
    else {
      uVar3 = (**(code **)(*param_3 + 0xb0))(param_3,param_2,param_4);
    }
    puVar7 = (undefined8 *)(**(code **)(*plVar2 + 8))(plVar2,local_e0,uVar3);
    puVar8 = puVar7 + 2;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    FUN_1801d24c0(param_6,puVar7,*puVar8);
    if (0xf < local_c8) {
      operator_delete(local_e0[0]);
    }
    break;
  case 8:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar4 = (**(code **)(*param_3 + 400))();
    }
    else {
      uVar4 = (**(code **)(*param_3 + 200))(param_3,param_2,param_4);
    }
    puVar8 = (undefined8 *)FUN_180183f40(*(undefined8 *)(param_4 + 0x70),uVar4);
    if (puVar8 == (undefined8 *)0x0) {
      uVar9 = FUN_1801d9ac0(local_60,&DAT_18021dae4,uVar4);
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x50))(plVar2,&local_200,uVar4,uVar9);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_1801d24c0(param_6,puVar7,*puVar8);
      if (0xf < local_1e8) {
        operator_delete((void *)CONCAT71(uStack_1ff,local_200));
      }
      local_1e8 = 0xf;
      local_1f0 = 0;
      local_200 = 0;
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
    else {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x50))(plVar2,local_a0,uVar4,*puVar8);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_1801d24c0(param_6,puVar7,*puVar8);
      if (0xf < local_88) {
        operator_delete(local_a0[0]);
      }
    }
    break;
  case 9:
    local_208 = 0xf;
    local_210 = 0;
    local_220 = 0;
    if (*(int *)(param_4 + 0x40) == 3) {
      local_268 = &local_220;
      puVar6 = (undefined1 *)(**(code **)(*param_3 + 0x1a0))(param_3);
    }
    else {
      puVar6 = (undefined1 *)(**(code **)(*param_3 + 0xd8))(param_3,param_2,param_4,&local_220);
    }
    local_228 = 0xf;
    local_230 = 0;
    local_240 = 0;
    if ((0 < (longlong)*(ulonglong *)(param_1 + 0x10)) &&
       (*(ulonglong *)(param_1 + 0x10) < *(ulonglong *)(puVar6 + 0x10))) {
      uVar9 = FUN_18008d0b0(puVar6,&local_1a0,0);
      puVar6 = (undefined1 *)FUN_18001f730(&local_180,uVar9,"...<truncated>...");
      if (&local_240 != puVar6) {
        if (0xf < local_228) {
          operator_delete((void *)CONCAT71(uStack_23f,local_240));
        }
        local_228 = 0xf;
        local_230 = 0;
        local_240 = 0;
        FUN_18001f540(&local_240,puVar6);
      }
      if (0xf < local_168) {
        operator_delete((void *)CONCAT71(uStack_17f,local_180));
      }
      local_168 = 0xf;
      local_170 = 0;
      local_180 = 0;
      if (0xf < local_188) {
        operator_delete((void *)CONCAT71(uStack_19f,local_1a0));
      }
      local_188 = 0xf;
      local_190 = 0;
      local_1a0 = 0;
      puVar6 = &local_240;
    }
    if (*(int *)(param_4 + 0x3c) == 9) {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x40))(plVar2,&local_1e0);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_1801d24c0(param_6,puVar7,*puVar8);
      if (0xf < local_1c8) {
        operator_delete((void *)CONCAT71(uStack_1df,local_1e0));
      }
      local_1c8 = 0xf;
      local_1d0 = 0;
      local_1e0 = 0;
    }
    else {
      puVar7 = (undefined8 *)(**(code **)(*plVar2 + 0x48))(plVar2,&local_1c0,puVar6);
      puVar8 = puVar7 + 2;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      FUN_1801d24c0(param_6,puVar7,*puVar8);
      if (0xf < local_1a8) {
        operator_delete((void *)CONCAT71(uStack_1bf,local_1c0));
      }
      local_1a8 = 0xf;
      local_1b0 = 0;
      local_1c0 = 0;
    }
    if (0xf < local_228) {
      operator_delete((void *)CONCAT71(uStack_23f,local_240));
    }
    local_228 = 0xf;
    local_230 = 0;
    local_240 = 0;
    if (0xf < local_208) {
      operator_delete((void *)CONCAT71(uStack_21f,local_220));
    }
    break;
  case 10:
    if (*(int *)(param_4 + 0x40) == 3) {
      uVar9 = (**(code **)(*param_3 + 0x198))();
    }
    else {
      uVar9 = (**(code **)(*param_3 + 0xd0))(param_3,param_2,param_4,0);
    }
    FUN_1801d22f0(param_1,uVar9,param_6);
  }
  return;
}

