
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180181630(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  undefined8 uVar5;
  uint uVar6;
  ulonglong uVar8;
  undefined1 auStack_368 [32];
  char *local_348;
  undefined8 *local_340;
  undefined8 *local_338;
  undefined8 *local_330;
  undefined8 *local_328;
  undefined8 *local_320;
  longlong *local_318;
  undefined1 **local_310;
  undefined8 local_308;
  undefined1 local_300;
  undefined7 uStack_2ff;
  undefined8 local_2f0;
  ulonglong local_2e8;
  char local_2d8 [8];
  undefined1 local_2d0 [16];
  undefined1 local_2c0;
  undefined7 uStack_2bf;
  undefined8 local_2b0;
  ulonglong local_2a8;
  undefined1 local_2a0;
  undefined7 uStack_29f;
  longlong local_290;
  ulonglong local_288;
  undefined8 *local_280;
  undefined8 *local_278;
  undefined8 uStack_270;
  undefined2 local_268;
  char local_266;
  undefined1 local_260;
  undefined7 uStack_25f;
  undefined8 local_250;
  ulonglong local_248;
  undefined1 *local_238;
  undefined4 local_230;
  ulonglong local_220;
  undefined8 local_208;
  undefined4 local_200;
  undefined8 local_1d8;
  undefined4 local_1d0;
  undefined8 local_1a8;
  undefined4 local_1a0;
  longlong local_178;
  undefined4 local_170;
  longlong local_148;
  undefined4 local_140;
  undefined8 local_118;
  undefined4 local_110;
  undefined1 *local_e8;
  undefined4 local_e0;
  undefined8 local_b8;
  undefined4 local_b0;
  undefined8 local_88;
  undefined4 local_80;
  ulonglong local_58;
  ulonglong uVar7;
  
  local_308 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_368;
  local_2e8 = 0xf;
  uVar7 = 0;
  local_2f0 = 0;
  local_300 = 0;
  FUN_18003b590(&local_300,(longlong)(param_2 * 2),0x20);
  local_2a8 = 0xf;
  local_2b0 = 0;
  local_2c0 = 0;
  local_288 = 0xf;
  local_290 = 0;
  local_2a0 = 0;
  local_280 = (undefined8 *)0x0;
  local_278 = (undefined8 *)0x0;
  uStack_270 = 0;
  local_268 = *(undefined2 *)param_4;
  local_266 = param_4[2];
  local_248 = 0xf;
  local_250 = 0;
  local_260 = 0;
  FUN_180006470(&local_260,&local_300,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar4 = FUN_180185070(param_1,local_2d0);
    local_2d8[0] = '\x01';
    if (cVar4 != '\0') goto LAB_18018171d;
  }
  local_2d8[0] = '\0';
LAB_18018171d:
  FUN_1801771c0(local_2d8,param_3);
  plVar1 = (longlong *)*param_1;
  local_148 = (longlong)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    local_148 = *plVar1;
  }
  local_140 = (undefined4)plVar1[2];
  local_e8 = &local_300;
  if (0xf < local_2e8) {
    local_e8 = (undefined1 *)CONCAT71(uStack_2ff,local_300);
  }
  local_e0 = (undefined4)local_2f0;
  local_238 = (undefined1 *)0x0;
  local_230 = 0xffffffff;
  local_178 = 0;
  local_170 = 0xffffffff;
  local_88 = 0;
  local_80 = 0xffffffff;
  local_118 = 0;
  local_110 = 0xffffffff;
  local_208 = 0;
  local_200 = 0xffffffff;
  local_b8 = 0;
  local_b0 = 0xffffffff;
  local_1d8 = 0;
  local_1d0 = 0xffffffff;
  local_1a8 = 0;
  local_1a0 = 0xffffffff;
  local_310 = &local_238;
  local_318 = &local_178;
  local_320 = &local_88;
  local_328 = &local_118;
  local_330 = &local_208;
  local_338 = &local_b8;
  local_340 = &local_1d8;
  local_348 = (char *)&local_1a8;
  FUN_1801d9bd0(param_3,"$0 oneof $1 {",&local_e8,&local_148);
  FUN_180184320(param_2 + 1,param_1[5],param_3);
  if (param_4[2] == '\0') {
    uVar8 = uVar7;
    if (0 < *(int *)((longlong)param_1 + 0x1c)) {
      do {
        local_348 = param_4;
        FUN_180180d30(*(undefined8 *)(uVar8 + param_1[4]),param_2 + 1,1,param_3);
        uVar6 = (int)uVar7 + 1;
        uVar7 = (ulonglong)uVar6;
        uVar8 = uVar8 + 8;
      } while ((int)uVar6 < *(int *)((longlong)param_1 + 0x1c));
    }
    local_238 = &local_300;
    if (0xf < local_2e8) {
      local_238 = (undefined1 *)CONCAT71(uStack_2ff,local_300);
    }
    local_230 = (undefined4)local_2f0;
    local_e8 = (undefined1 *)0x0;
    local_e0 = 0xffffffff;
    local_148 = 0;
    local_140 = 0xffffffff;
    local_1a8 = 0;
    local_1a0 = 0xffffffff;
    local_1d8 = 0;
    local_1d0 = 0xffffffff;
    local_b8 = 0;
    local_b0 = 0xffffffff;
    local_208 = 0;
    local_200 = 0xffffffff;
    local_118 = 0;
    local_110 = 0xffffffff;
    local_88 = 0;
    local_80 = 0xffffffff;
    local_178 = 0;
    local_170 = 0xffffffff;
    local_310 = &local_e8;
    local_318 = &local_148;
    local_320 = &local_1a8;
    local_328 = &local_1d8;
    local_330 = &local_b8;
    local_338 = &local_208;
    local_340 = &local_118;
    local_348 = (char *)&local_88;
    FUN_1801d9bd0(param_3,&DAT_18020cb50,&local_238,&local_178);
  }
  else {
    FUN_18001f5e0(param_3," ... }\n",7);
  }
  if ((local_2d8[0] != '\0') && (local_290 != 0)) {
    uVar5 = FUN_180184070(local_2d8,&local_238,&local_2a0);
    FUN_18001f7a0(param_3,uVar5,0,0xffffffffffffffff);
    if (0xf < local_220) {
      operator_delete(local_238);
    }
  }
  if (0xf < local_248) {
    operator_delete((void *)CONCAT71(uStack_25f,local_260));
  }
  puVar3 = local_278;
  local_248 = 0xf;
  local_250 = 0;
  local_260 = 0;
  puVar2 = local_280;
  if (local_280 != (undefined8 *)0x0) {
    for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
      if (0xf < (ulonglong)puVar2[3]) {
        operator_delete((void *)*puVar2);
      }
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    operator_delete(local_280);
    local_280 = (undefined8 *)0x0;
    local_278 = (undefined8 *)0x0;
    uStack_270 = 0;
  }
  if (0xf < local_288) {
    operator_delete((void *)CONCAT71(uStack_29f,local_2a0));
  }
  local_288 = 0xf;
  local_290 = 0;
  local_2a0 = 0;
  if (0xf < local_2a8) {
    operator_delete((void *)CONCAT71(uStack_2bf,local_2c0));
  }
  local_2a8 = 0xf;
  local_2b0 = 0;
  local_2c0 = 0;
  if (0xf < local_2e8) {
    operator_delete((void *)CONCAT71(uStack_2ff,local_300));
  }
  return;
}

