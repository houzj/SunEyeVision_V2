
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180180870(undefined8 *param_1,int param_2,undefined8 param_3,char *param_4)

{
  longlong *plVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_368 [32];
  undefined1 **local_348;
  undefined8 *local_340;
  undefined8 *local_338;
  undefined8 *local_330;
  undefined8 *local_328;
  undefined8 *local_320;
  undefined1 **local_318;
  undefined1 **local_310;
  undefined8 local_308;
  undefined1 local_300;
  undefined7 uStack_2ff;
  undefined8 local_2f0;
  ulonglong local_2e8;
  undefined1 local_2e0;
  undefined7 uStack_2df;
  undefined8 local_2d0;
  ulonglong local_2c8;
  char local_2b8 [8];
  undefined1 local_2b0 [16];
  undefined1 local_2a0;
  undefined7 uStack_29f;
  undefined8 local_290;
  ulonglong local_288;
  undefined1 local_280;
  undefined7 uStack_27f;
  longlong local_270;
  ulonglong local_268;
  undefined8 local_260;
  undefined8 local_258;
  undefined8 uStack_250;
  undefined2 local_248;
  char local_246;
  undefined1 local_240;
  undefined7 uStack_23f;
  undefined8 local_230;
  ulonglong local_228;
  undefined1 *local_218;
  undefined4 local_210;
  undefined1 local_20c [12];
  ulonglong local_200;
  undefined8 local_1e8;
  undefined4 local_1e0;
  undefined8 local_1b8;
  undefined4 local_1b0;
  undefined8 local_188;
  undefined4 local_180;
  undefined8 local_158;
  undefined4 local_150;
  undefined1 *local_128;
  undefined4 local_120;
  undefined1 *local_f8;
  undefined4 local_f0;
  undefined1 *local_c8;
  undefined4 local_c0;
  undefined8 local_98;
  undefined4 local_90;
  undefined1 *local_68;
  undefined4 local_60;
  ulonglong local_38;
  
  local_308 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_368;
  local_2c8 = 0xf;
  local_2d0 = 0;
  local_2e0 = 0;
  FUN_18003b590(&local_2e0,(longlong)(param_2 * 2),0x20);
  local_288 = 0xf;
  local_290 = 0;
  local_2a0 = 0;
  local_268 = 0xf;
  local_270 = 0;
  local_280 = 0;
  local_260 = 0;
  local_258 = 0;
  uStack_250 = 0;
  local_248 = *(undefined2 *)param_4;
  local_246 = param_4[2];
  local_228 = 0xf;
  local_230 = 0;
  local_240 = 0;
  FUN_180006470(&local_240,&local_2e0,0,0xffffffffffffffff);
  if (*param_4 != '\0') {
    cVar2 = FUN_180184cf0(param_1,local_2b0);
    local_2b8[0] = '\x01';
    if (cVar2 != '\0') goto LAB_180180957;
  }
  local_2b8[0] = '\0';
LAB_180180957:
  FUN_1801771c0(local_2b8,param_3);
  local_218 = (undefined1 *)FUN_1801af530(*(undefined4 *)(param_1 + 2),local_20c);
  lVar4 = -1;
  do {
    lVar4 = lVar4 + 1;
  } while (local_218[lVar4] != '\0');
  local_210 = (undefined4)lVar4;
  plVar1 = (longlong *)*param_1;
  local_128 = (undefined1 *)plVar1;
  if (0xf < (ulonglong)plVar1[3]) {
    local_128 = (undefined1 *)*plVar1;
  }
  local_120 = (undefined4)plVar1[2];
  local_c8 = &local_2e0;
  if (0xf < local_2c8) {
    local_c8 = (undefined1 *)CONCAT71(uStack_2df,local_2e0);
  }
  local_c0 = (undefined4)local_2d0;
  local_f8 = (undefined1 *)0x0;
  local_f0 = 0xffffffff;
  local_68 = (undefined1 *)0x0;
  local_60 = 0xffffffff;
  local_1e8 = 0;
  local_1e0 = 0xffffffff;
  local_158 = 0;
  local_150 = 0xffffffff;
  local_98 = 0;
  local_90 = 0xffffffff;
  local_1b8 = 0;
  local_1b0 = 0xffffffff;
  local_188 = 0;
  local_180 = 0xffffffff;
  local_310 = &local_f8;
  local_318 = &local_68;
  local_320 = &local_1e8;
  local_328 = &local_158;
  local_330 = &local_98;
  local_338 = &local_1b8;
  local_340 = &local_188;
  local_348 = &local_218;
  FUN_1801d9bd0(param_3,"$0$1 = $2",&local_c8,&local_128);
  local_2e8 = 0xf;
  local_2f0 = 0;
  local_300 = 0;
  cVar2 = FUN_180183f80(param_2,param_1[4],&local_300);
  if (cVar2 != '\0') {
    local_218 = &local_300;
    if (0xf < local_2e8) {
      local_218 = (undefined1 *)CONCAT71(uStack_2ff,local_300);
    }
    local_210 = (undefined4)local_2f0;
    local_c8 = (undefined1 *)0x0;
    local_c0 = 0xffffffff;
    local_128 = (undefined1 *)0x0;
    local_120 = 0xffffffff;
    local_188 = 0;
    local_180 = 0xffffffff;
    local_1b8 = 0;
    local_1b0 = 0xffffffff;
    local_98 = 0;
    local_90 = 0xffffffff;
    local_158 = 0;
    local_150 = 0xffffffff;
    local_1e8 = 0;
    local_1e0 = 0xffffffff;
    local_68 = (undefined1 *)0x0;
    local_60 = 0xffffffff;
    local_f8 = (undefined1 *)0x0;
    local_f0 = 0xffffffff;
    local_310 = &local_c8;
    local_318 = &local_128;
    local_320 = &local_188;
    local_328 = &local_1b8;
    local_330 = &local_98;
    local_338 = &local_158;
    local_340 = &local_1e8;
    local_348 = &local_68;
    FUN_1801d9bd0(param_3," [$0]",&local_218,&local_f8);
  }
  FUN_18001f5e0(param_3,&DAT_18020cb44,2);
  if ((local_2b8[0] != '\0') && (local_270 != 0)) {
    uVar3 = FUN_180184070(local_2b8,&local_218,&local_280);
    FUN_18001f7a0(param_3,uVar3,0,0xffffffffffffffff);
    if (0xf < local_200) {
      operator_delete(local_218);
    }
  }
  if (0xf < local_2e8) {
    operator_delete((void *)CONCAT71(uStack_2ff,local_300));
  }
  local_2e8 = 0xf;
  local_2f0 = 0;
  local_300 = 0;
  if (0xf < local_228) {
    operator_delete((void *)CONCAT71(uStack_23f,local_240));
  }
  local_228 = 0xf;
  local_230 = 0;
  local_240 = 0;
  FUN_18008d790(&local_260);
  if (0xf < local_268) {
    operator_delete((void *)CONCAT71(uStack_27f,local_280));
  }
  local_268 = 0xf;
  local_270 = 0;
  local_280 = 0;
  if (0xf < local_288) {
    operator_delete((void *)CONCAT71(uStack_29f,local_2a0));
  }
  local_288 = 0xf;
  local_290 = 0;
  local_2a0 = 0;
  if (0xf < local_2c8) {
    operator_delete((void *)CONCAT71(uStack_2df,local_2e0));
  }
  return;
}

