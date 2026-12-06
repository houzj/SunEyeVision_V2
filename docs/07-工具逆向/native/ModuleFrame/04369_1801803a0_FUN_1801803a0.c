
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801803a0(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  int iVar6;
  undefined1 auStack_358 [32];
  undefined8 *local_338;
  undefined8 *local_330;
  undefined8 *local_328;
  undefined8 *local_320;
  undefined8 *local_318;
  undefined8 *local_310;
  longlong *local_308;
  undefined1 **local_300;
  undefined8 local_2f8;
  undefined1 local_2f0;
  undefined7 uStack_2ef;
  undefined8 local_2e0;
  ulonglong local_2d8;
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
  undefined8 *local_270;
  undefined8 *local_268;
  undefined8 uStack_260;
  undefined2 local_258;
  char local_256;
  undefined1 local_250;
  undefined7 uStack_24f;
  undefined8 local_240;
  ulonglong local_238;
  undefined1 *local_228;
  undefined4 local_220;
  ulonglong local_210;
  undefined8 local_1f8;
  undefined4 local_1f0;
  undefined8 local_1c8;
  undefined4 local_1c0;
  undefined8 local_198;
  undefined4 local_190;
  undefined8 local_168;
  undefined4 local_160;
  longlong local_138;
  undefined4 local_130;
  undefined8 local_108;
  undefined4 local_100;
  undefined1 *local_d8;
  undefined4 local_d0;
  undefined8 local_a8;
  undefined4 local_a0;
  undefined8 local_78;
  undefined4 local_70;
  ulonglong local_48;
  
  local_2f8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_358;
  local_2d8 = 0xf;
  iVar6 = 0;
  local_2e0 = 0;
  local_2f0 = 0;
  FUN_18003b590(&local_2f0,(longlong)(param_2 * 2),0x20);
  local_298 = 0xf;
  local_2a0 = 0;
  local_2b0 = 0;
  local_278 = 0xf;
  local_280 = 0;
  local_290 = 0;
  local_270 = (undefined8 *)0x0;
  local_268 = (undefined8 *)0x0;
  uStack_260 = 0;
  local_258 = *(undefined2 *)param_4;
  local_256 = param_4[2];
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  FUN_180006470(&local_250,&local_2f0,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar4 = FUN_180184c80(param_1,local_2c0);
    local_2c8[0] = '\x01';
    if (cVar4 != '\0') goto LAB_180180488;
  }
  local_2c8[0] = '\0';
LAB_180180488:
  FUN_1801771c0(local_2c8,param_3);
  plVar1 = (longlong *)*param_1;
  local_138 = (longlong)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    local_138 = *plVar1;
  }
  local_130 = (undefined4)plVar1[2];
  local_d8 = &local_2f0;
  if (0xf < local_2d8) {
    local_d8 = (undefined1 *)CONCAT71(uStack_2ef,local_2f0);
  }
  local_d0 = (undefined4)local_2e0;
  local_228 = (undefined1 *)0x0;
  local_220 = 0xffffffff;
  local_168 = 0;
  local_160 = 0xffffffff;
  local_78 = 0;
  local_70 = 0xffffffff;
  local_108 = 0;
  local_100 = 0xffffffff;
  local_1f8 = 0;
  local_1f0 = 0xffffffff;
  local_a8 = 0;
  local_a0 = 0xffffffff;
  local_1c8 = 0;
  local_1c0 = 0xffffffff;
  local_198 = 0;
  local_190 = 0xffffffff;
  local_300 = &local_228;
  local_308 = &local_168;
  local_310 = &local_78;
  local_318 = &local_108;
  local_320 = &local_1f8;
  local_328 = &local_a8;
  local_330 = &local_1c8;
  local_338 = &local_198;
  FUN_1801d9bd0(param_3,"$0enum $1 {\n",&local_d8,&local_138);
  FUN_180184320(param_2 + 1,param_1[4],param_3);
  if (0 < *(int *)((longlong)param_1 + 0x2c)) {
    do {
      FUN_180180870(param_1[6] + (longlong)iVar6 * 0x28,param_2 + 1,param_3,param_4);
      iVar6 = iVar6 + 1;
    } while (iVar6 < *(int *)((longlong)param_1 + 0x2c));
  }
  local_228 = &local_2f0;
  if (0xf < local_2d8) {
    local_228 = (undefined1 *)CONCAT71(uStack_2ef,local_2f0);
  }
  local_220 = (undefined4)local_2e0;
  local_d8 = (undefined1 *)0x0;
  local_d0 = 0xffffffff;
  local_138 = 0;
  local_130 = 0xffffffff;
  local_198 = 0;
  local_190 = 0xffffffff;
  local_1c8 = 0;
  local_1c0 = 0xffffffff;
  local_a8 = 0;
  local_a0 = 0xffffffff;
  local_1f8 = 0;
  local_1f0 = 0xffffffff;
  local_108 = 0;
  local_100 = 0xffffffff;
  local_78 = 0;
  local_70 = 0xffffffff;
  local_168 = 0;
  local_160 = 0xffffffff;
  local_300 = &local_d8;
  local_308 = &local_138;
  local_310 = &local_198;
  local_318 = &local_1c8;
  local_320 = &local_a8;
  local_328 = &local_1f8;
  local_330 = &local_108;
  local_338 = &local_78;
  FUN_1801d9bd0(param_3,&DAT_18020cb50,&local_228,&local_168);
  if ((local_2c8[0] != '\0') && (local_280 != 0)) {
    uVar5 = FUN_180184070(local_2c8,&local_228,&local_290);
    FUN_18001f7a0(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < local_210) {
      operator_delete(local_228);
    }
  }
  if (0xf < local_238) {
    operator_delete((void *)CONCAT71(uStack_24f,local_250));
  }
  puVar3 = local_268;
  local_238 = 0xf;
  local_240 = 0;
  local_250 = 0;
  puVar2 = local_270;
  if (local_270 != (undefined8 *)0x0) {
    for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
      if (0xf < (ulonglong)puVar2[3]) {
        operator_delete((void *)*puVar2);
      }
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    operator_delete(local_270);
    local_270 = (undefined8 *)0x0;
    local_268 = (undefined8 *)0x0;
    uStack_260 = 0;
  }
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
  if (0xf < local_2d8) {
    operator_delete((void *)CONCAT71(uStack_2ef,local_2f0));
  }
  return;
}

