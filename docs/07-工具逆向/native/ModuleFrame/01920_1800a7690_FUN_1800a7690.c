
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800a7690(longlong param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  longlong *plVar5;
  longlong *plVar6;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar7;
  undefined1 auStack_2b8 [32];
  undefined4 *local_298;
  undefined4 local_290;
  longlong local_288;
  longlong *local_278;
  undefined8 local_270;
  undefined4 local_268;
  undefined1 local_264;
  undefined2 local_263;
  undefined1 local_261;
  undefined8 local_260;
  undefined4 local_258;
  undefined4 local_254;
  undefined1 local_250 [16];
  undefined8 local_240;
  undefined8 local_238;
  undefined8 local_230;
  undefined8 local_228;
  undefined8 local_220;
  undefined8 local_218;
  undefined8 local_210;
  undefined8 local_208;
  undefined8 local_200;
  undefined8 local_1f8;
  undefined8 local_1f0;
  undefined8 local_1e8;
  undefined8 local_1e0;
  undefined8 local_1d8;
  undefined8 local_1d0;
  undefined8 local_1c8;
  undefined1 local_1c0 [376];
  ulonglong local_48;
  
  local_270 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2b8;
  param_2 = (longlong *)*param_2;
  plVar5 = (longlong *)*param_2;
  if (plVar5 != param_2) {
    local_278 = (longlong *)local_250;
    do {
      local_238 = 0xf;
      local_240 = 0;
      local_250[0] = 0;
      local_230 = 0;
      local_228 = 0;
      local_220 = 0;
      local_218 = 0;
      local_210 = 0;
      local_208 = 0;
      local_200 = 0;
      local_1f8 = 0;
      local_1f0 = 0;
      local_1e8 = 0;
      local_1e0 = 0;
      local_1d8 = 0;
      local_1d0 = 0;
      local_1c8 = 0;
      FUN_180006300(local_250,&DAT_18021cf35,0);
      FUN_1800a0430(local_1c0);
      local_268 = *(undefined4 *)(param_1 + 0x130);
      local_264 = 0;
      local_263 = 0;
      local_261 = 0;
      local_260 = *(undefined8 *)(param_1 + 0xf8);
      lVar1 = plVar5[2];
      plVar6 = plVar5 + 3;
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      local_298 = &local_258;
      iVar3 = FUN_18012e5e0();
      if (iVar3 == 0) {
        local_258 = (undefined4)plVar5[2];
        local_254 = *(undefined4 *)((longlong)plVar5 + 0x14);
        uVar7 = extraout_XMM0_Da;
        if ((longlong *)local_250 != plVar6) {
          uVar7 = FUN_180006470(local_250,plVar6,0,0xffffffffffffffff);
        }
        lVar1 = *param_3;
        lVar4 = FUN_1800a9440(uVar7,lVar1,*(undefined8 *)(lVar1 + 8),&local_258);
        if (param_3[1] == 0x7a44c6afc2dd9b) {
          std::_Xlength_error("list<T> too long");
          return 0;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar1 + 8) = lVar4;
        **(longlong **)(lVar4 + 8) = lVar4;
      }
      else {
        cVar2 = FUN_18001dbc0(4);
        if (cVar2 != '\0') {
          if (0xf < (ulonglong)plVar5[6]) {
            plVar6 = (longlong *)*plVar6;
          }
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = 0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          local_298 = (undefined4 *)CONCAT44(local_298._4_4_,0x5e9);
          local_290 = (int)lVar1;
          local_288 = (longlong)plVar6;
          FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Can not find group[%d] output[%s] sub",
                        "CGroupNode::PrepareGroupOutputSubscribe");
        }
      }
      FUN_1800a7970(local_1c0);
      FUN_1800a04c0(local_250);
      plVar5 = (longlong *)*plVar5;
    } while (plVar5 != param_2);
  }
  return 0;
}

