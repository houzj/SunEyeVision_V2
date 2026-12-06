
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

void FUN_180180d30(undefined8 *param_1,int param_2,int param_3,undefined8 param_4,char *param_5)

{
  bool bVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined1 *puVar4;
  longlong lVar5;
  undefined1 *puVar6;
  char *pcVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined1 auStack_3e8 [32];
  undefined8 **local_3c8;
  undefined8 **local_3c0;
  undefined8 **local_3b8;
  undefined8 **local_3b0;
  undefined8 **local_3a8;
  undefined8 **local_3a0;
  undefined8 **local_398;
  undefined8 **local_390;
  undefined8 local_388;
  undefined1 local_380;
  undefined7 uStack_37f;
  undefined8 local_370;
  ulonglong local_368;
  undefined8 local_360 [2];
  longlong local_350;
  ulonglong local_348;
  undefined1 local_340;
  undefined7 uStack_33f;
  undefined8 local_330;
  ulonglong local_328;
  undefined1 local_320;
  undefined7 uStack_31f;
  undefined8 local_310;
  ulonglong local_308;
  undefined8 *local_300;
  undefined4 local_2f8;
  undefined1 local_2f4 [12];
  ulonglong local_2e8;
  char local_2c8 [8];
  undefined1 local_2c0 [16];
  undefined1 local_2b0;
  undefined7 uStack_2af;
  undefined8 local_2a0;
  ulonglong local_298;
  undefined1 local_290;
  undefined7 uStack_28f;
  longlong local_280;
  ulonglong local_278;
  undefined8 local_270;
  undefined8 local_268;
  undefined8 uStack_260;
  undefined2 local_258;
  char local_256;
  undefined1 local_250;
  undefined7 uStack_24f;
  undefined8 local_240;
  ulonglong local_238;
  undefined8 *local_228;
  undefined4 local_220;
  undefined8 local_1f8;
  undefined4 local_1f0;
  undefined8 *local_1c8;
  undefined4 local_1c0;
  undefined1 *local_198;
  undefined4 local_190;
  undefined8 local_168;
  undefined4 local_160;
  undefined8 local_138;
  undefined4 local_130;
  undefined8 *local_108;
  undefined4 local_100;
  undefined8 *local_d8;
  undefined4 local_d0;
  undefined8 *local_a8;
  undefined4 local_a0;
  undefined8 *local_78;
  undefined4 local_70;
  ulonglong local_48;
  
  local_388 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_3e8;
  local_308 = 0xf;
  lVar8 = 0;
  local_310 = 0;
  local_320 = 0;
  FUN_18003b590(&local_320,(longlong)(param_2 * 2));
  local_368 = 0xf;
  local_370 = 0;
  local_380 = 0;
  if ((*(int *)((longlong)param_1 + 0x3c) == 0xb) &&
     (*(char *)(*(longlong *)(param_1[0xd] + 0x20) + 0x4b) != '\0')) {
    puVar3 = (undefined8 *)FUN_180182d90(*(longlong *)(param_1[0xd] + 0x30) + 0x90,&local_300);
    local_108 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      local_108 = (undefined8 *)*puVar3;
    }
    local_100 = (undefined4)puVar3[2];
    puVar3 = (undefined8 *)FUN_180182d90(*(undefined8 *)(param_1[0xd] + 0x30),&local_340);
    local_a8 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      local_a8 = (undefined8 *)*puVar3;
    }
    local_a0 = (undefined4)puVar3[2];
    local_78 = (undefined8 *)0x0;
    local_70 = 0xffffffff;
    local_198 = (undefined1 *)0x0;
    local_190 = 0xffffffff;
    local_228 = (undefined8 *)0x0;
    local_220 = 0xffffffff;
    local_1c8 = (undefined8 *)0x0;
    local_1c0 = 0xffffffff;
    local_d8 = (undefined8 *)0x0;
    local_d0 = 0xffffffff;
    local_138 = 0;
    local_130 = 0xffffffff;
    local_1f8 = 0;
    local_1f0 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_390 = &local_78;
    local_398 = (undefined8 **)&local_198;
    local_3a0 = &local_228;
    local_3a8 = &local_1c8;
    local_3b0 = &local_d8;
    local_3b8 = (undefined8 **)&local_138;
    local_3c0 = (undefined8 **)&local_1f8;
    local_3c8 = (undefined8 **)&local_168;
    FUN_1801d9bd0(&local_380,"map<$0, $1>",&local_a8,&local_108);
    if (0xf < local_328) {
      operator_delete((void *)CONCAT71(uStack_33f,local_340));
    }
    local_328 = 0xf;
    local_330 = 0;
    local_340 = 0;
  }
  else {
    puVar3 = (undefined8 *)FUN_180182d90(param_1,&local_300);
    if ((undefined8 *)&local_380 != puVar3) {
      if (0xf < local_368) {
        operator_delete((void *)CONCAT71(uStack_37f,local_380));
      }
      local_368 = 0xf;
      local_370 = 0;
      local_380 = 0;
      FUN_18001f540(&local_380,puVar3);
    }
  }
  if (0xf < local_2e8) {
    operator_delete(local_300);
  }
  local_348 = 0xf;
  local_350 = 0;
  local_360[0]._0_1_ = 0;
  if ((param_3 == 0) &&
     ((*(int *)((longlong)param_1 + 0x3c) != 0xb ||
      (*(char *)(*(longlong *)(param_1[0xd] + 0x20) + 0x4b) == '\0')))) {
    pcVar7 = (&PTR_s_ERROR_18020a178)[*(int *)(param_1 + 8)];
    lVar5 = lVar8;
    if (*pcVar7 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (pcVar7[lVar5] != '\0');
    }
    FUN_180006300(local_360,pcVar7,lVar5);
    puVar6 = (undefined1 *)local_360;
    if (0xf < local_348) {
      puVar6 = (undefined1 *)CONCAT71(local_360[0]._1_7_,(undefined1)local_360[0]);
    }
    puVar4 = (undefined1 *)local_360;
    if (0xf < local_348) {
      puVar4 = (undefined1 *)CONCAT71(local_360[0]._1_7_,(undefined1)local_360[0]);
    }
    lVar5 = lVar8;
    if (puVar6 + local_350 != (undefined1 *)0x0) {
      lVar5 = (longlong)(puVar6 + local_350) - (longlong)puVar4;
    }
    FUN_180191cf0(local_360,lVar5,1,0x20);
  }
  local_298 = 0xf;
  local_2a0 = 0;
  local_2b0 = 0;
  local_278 = 0xf;
  local_280 = 0;
  local_290 = 0;
  local_270 = 0;
  local_268 = 0;
  uStack_260 = 0;
  local_258 = *(undefined2 *)param_5;
  local_256 = param_5[2];
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  FUN_180006470(&local_250,&local_320,0,0xffffffffffffffff);
  if (*param_5 == '\0') {
LAB_1801810de:
    local_2c8[0] = '\0';
  }
  else {
    cVar2 = FUN_180184d60(param_1,local_2c0);
    local_2c8[0] = '\x01';
    if (cVar2 == '\0') goto LAB_1801810de;
  }
  FUN_1801771c0(local_2c8,param_4);
  local_300 = (undefined8 *)FUN_1801af530(*(undefined4 *)(param_1 + 7),local_2f4);
  lVar5 = -1;
  do {
    lVar5 = lVar5 + 1;
  } while (*(char *)((longlong)local_300 + lVar5) != '\0');
  local_2f8 = (undefined4)lVar5;
  if (*(int *)((longlong)param_1 + 0x3c) == 10) {
    puVar3 = *(undefined8 **)param_1[0xd];
  }
  else {
    puVar3 = (undefined8 *)*param_1;
  }
  local_d8 = puVar3;
  if (0xf < (ulonglong)puVar3[3]) {
    local_d8 = (undefined8 *)*puVar3;
  }
  local_d0 = (undefined4)puVar3[2];
  local_1c8 = (undefined8 *)&local_380;
  if (0xf < local_368) {
    local_1c8 = (undefined8 *)CONCAT71(uStack_37f,local_380);
  }
  local_1c0 = (undefined4)local_370;
  local_228 = local_360;
  if (0xf < local_348) {
    local_228 = (undefined8 *)CONCAT71(local_360[0]._1_7_,(undefined1)local_360[0]);
  }
  local_220 = (undefined4)local_350;
  local_198 = &local_320;
  if (0xf < local_308) {
    local_198 = (undefined1 *)CONCAT71(uStack_31f,local_320);
  }
  local_190 = (undefined4)local_310;
  local_a8 = (undefined8 *)0x0;
  local_a0 = 0xffffffff;
  local_108 = (undefined8 *)0x0;
  local_100 = 0xffffffff;
  local_168 = 0;
  local_160 = 0xffffffff;
  local_1f8 = 0;
  local_1f0 = 0xffffffff;
  local_138 = 0;
  local_130 = 0xffffffff;
  local_390 = &local_a8;
  local_398 = &local_108;
  local_3a0 = (undefined8 **)&local_168;
  local_3a8 = (undefined8 **)&local_1f8;
  local_3b0 = (undefined8 **)&local_138;
  local_3b8 = &local_300;
  local_3c0 = &local_d8;
  local_3c8 = &local_1c8;
  FUN_1801d9bd0(param_4,"$0$1$2 $3 = $4",&local_198,&local_228);
  bVar1 = false;
  if (*(char *)(param_1 + 0x10) != '\0') {
    bVar1 = true;
    puVar3 = (undefined8 *)FUN_180181cf0(param_1,&local_300,1);
    local_78 = puVar3;
    if (0xf < (ulonglong)puVar3[3]) {
      local_78 = (undefined8 *)*puVar3;
    }
    local_70 = (undefined4)puVar3[2];
    local_a8 = (undefined8 *)0x0;
    local_a0 = 0xffffffff;
    local_108 = (undefined8 *)0x0;
    local_100 = 0xffffffff;
    local_168 = 0;
    local_160 = 0xffffffff;
    local_1f8 = 0;
    local_1f0 = 0xffffffff;
    local_138 = 0;
    local_130 = 0xffffffff;
    local_d8 = (undefined8 *)0x0;
    local_d0 = 0xffffffff;
    local_1c8 = (undefined8 *)0x0;
    local_1c0 = 0xffffffff;
    local_228 = (undefined8 *)0x0;
    local_220 = 0xffffffff;
    local_198 = (undefined1 *)0x0;
    local_190 = 0xffffffff;
    local_390 = &local_a8;
    local_398 = &local_108;
    local_3a0 = (undefined8 **)&local_168;
    local_3a8 = (undefined8 **)&local_1f8;
    local_3b0 = (undefined8 **)&local_138;
    local_3b8 = &local_d8;
    local_3c0 = &local_1c8;
    local_3c8 = &local_228;
    FUN_1801d9bd0(param_4," [default = $0",&local_78,&local_198);
    if (0xf < local_2e8) {
      operator_delete(local_300);
    }
  }
  local_328 = 0xf;
  local_330 = 0;
  local_340 = 0;
  cVar2 = FUN_180183f80(param_2,param_1[0xf]);
  if (cVar2 == '\0') {
    if (bVar1) goto LAB_18018144c;
  }
  else {
    pcVar7 = " [";
    if (bVar1) {
      pcVar7 = ", ";
    }
    if (*pcVar7 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (pcVar7[lVar8] != '\0');
    }
    FUN_18001f5e0(param_4,pcVar7,lVar8);
    FUN_18001f7a0(param_4,&local_340,0,0xffffffffffffffff);
LAB_18018144c:
    FUN_18001f5e0(param_4,&DAT_18020cb94,1);
  }
  if (*(int *)((longlong)param_1 + 0x3c) == 10) {
    if (param_5[1] == '\0') {
      local_3c8 = (undefined8 **)((ulonglong)local_3c8 & 0xffffffffffffff00);
      FUN_18017efc0(param_1[0xd],param_2,param_4,param_5);
      goto LAB_1801814ab;
    }
    uVar9 = 10;
    pcVar7 = " { ... };\n";
  }
  else {
    uVar9 = 2;
    pcVar7 = ";\n";
  }
  FUN_18001f5e0(param_4,pcVar7,uVar9);
LAB_1801814ab:
  if ((local_2c8[0] != '\0') && (local_280 != 0)) {
    uVar9 = FUN_180184070(local_2c8,&local_300,&local_290);
    FUN_18001f7a0(param_4,uVar9,0,0xffffffffffffffff);
    if (0xf < local_2e8) {
      operator_delete(local_300);
    }
  }
  if (0xf < local_328) {
    operator_delete((void *)CONCAT71(uStack_33f,local_340));
  }
  if (0xf < local_238) {
    operator_delete((void *)CONCAT71(uStack_24f,local_250));
  }
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  FUN_18008d790(&local_270);
  if (0xf < local_278) {
    operator_delete((void *)CONCAT71(uStack_28f,local_290));
  }
  local_278 = 0xf;
  local_280 = 0;
  local_290 = 0;
  if (0xf < local_298) {
    operator_delete((void *)CONCAT71(uStack_2af,local_2b0));
  }
  local_298 = 0xf;
  local_2a0 = 0;
  local_2b0 = 0;
  if (0xf < local_348) {
    operator_delete((void *)CONCAT71(local_360[0]._1_7_,(undefined1)local_360[0]));
  }
  local_348 = 0xf;
  local_350 = 0;
  local_360[0]._0_1_ = 0;
  if (0xf < local_368) {
    operator_delete((void *)CONCAT71(uStack_37f,local_380));
  }
  local_368 = 0xf;
  local_370 = 0;
  local_380 = 0;
  if (0xf < local_308) {
    operator_delete((void *)CONCAT71(uStack_31f,local_320));
  }
  return;
}

