
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

longlong * FUN_1800c4fd0(longlong param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  wchar_t *pwVar4;
  FILE *_File;
  longlong lVar5;
  longlong *plVar6;
  char *pcVar7;
  undefined8 *puVar8;
  longlong lVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined1 auStack_5d8 [32];
  undefined4 local_5b8;
  undefined4 local_5b0;
  wchar_t *local_5a8;
  longlong local_598;
  longlong local_590;
  undefined8 local_588;
  undefined **local_578 [7];
  undefined8 *local_540;
  uint local_500;
  void *local_4f8;
  undefined8 uStack_4f0;
  undefined1 *local_4d0;
  undefined1 local_4c8 [88];
  undefined1 local_470 [128];
  undefined1 local_3f0 [128];
  undefined1 local_370 [128];
  undefined1 local_2f0 [136];
  wchar_t local_268;
  undefined6 uStack_266;
  longlong local_258;
  ulonglong local_250;
  undefined8 local_248 [2];
  undefined8 local_238;
  ulonglong local_230;
  undefined8 local_228 [2];
  undefined8 local_218;
  ulonglong local_210;
  undefined2 local_208;
  undefined6 uStack_206;
  undefined8 local_1f8;
  ulonglong local_1f0;
  undefined2 local_1e8;
  undefined6 uStack_1e6;
  undefined8 local_1d8;
  ulonglong local_1d0;
  void *local_1c8 [3];
  ulonglong local_1b0;
  undefined1 local_1a8;
  undefined7 uStack_1a7;
  undefined8 local_198;
  ulonglong local_190;
  undefined **local_188 [2];
  undefined1 *local_178;
  undefined1 local_170 [248];
  char *local_78;
  char local_70 [40];
  ulonglong local_48;
  
  local_588 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_5d8;
  local_598 = param_2;
  FUN_1800c4210(param_1,&local_268,param_2);
  if (local_258 == 0) {
    plVar13 = (longlong *)0xe0000001;
  }
  else {
    uVar3 = FUN_18003ece0(local_1c8,&local_268,&DAT_18021da10);
    uVar3 = FUN_1800ab5d0(&local_208,uVar3,param_2);
    pwVar4 = (wchar_t *)FUN_18003e9c0(&local_1e8,uVar3,L".xml");
    plVar13 = (longlong *)0x0;
    if (&local_268 != pwVar4) {
      if (7 < local_250) {
        operator_delete((void *)CONCAT62(uStack_266,local_268));
      }
      local_250 = 7;
      local_258 = 0;
      local_268 = L'\0';
      FUN_18003ee10(&local_268,pwVar4);
    }
    if (7 < local_1d0) {
      operator_delete((void *)CONCAT62(uStack_1e6,local_1e8));
    }
    local_1d0 = 7;
    local_1d8 = 0;
    local_1e8 = 0;
    if (7 < local_1f0) {
      operator_delete((void *)CONCAT62(uStack_206,local_208));
    }
    local_1f0 = 7;
    local_1f8 = 0;
    local_208 = 0;
    if (7 < local_1b0) {
      operator_delete(local_1c8[0]);
    }
    local_230 = 0xf;
    local_238 = 0;
    local_248[0]._0_1_ = 0;
    local_210 = 0xf;
    local_218 = 0;
    local_228[0]._0_1_ = 0;
    pwVar4 = &local_268;
    if (7 < local_250) {
      pwVar4 = (wchar_t *)CONCAT62(uStack_266,local_268);
    }
    _File = _wfopen(pwVar4,L"rb");
    if (_File == (FILE *)0x0) {
      plVar13 = (longlong *)0xe0000201;
    }
    else {
      FUN_1801043c0(local_578);
      iVar2 = FUN_1801047e0(local_578,_File);
      if (iVar2 == 0) {
        for (; local_540 != (undefined8 *)0x0; local_540 = (undefined8 *)local_540[10]) {
          lVar5 = (**(code **)*local_540)(local_540);
          if (lVar5 != 0) {
            puVar14 = *(undefined8 **)(lVar5 + 0x38);
            if (puVar14 != (undefined8 *)0x0) goto LAB_1800c5268;
            break;
          }
        }
      }
      else {
        cVar1 = FUN_18001dbc0(4);
        if (cVar1 != '\0') {
          pwVar4 = &local_268;
          if (7 < local_250) {
            pwVar4 = (wchar_t *)CONCAT62(uStack_266,local_268);
          }
          uVar3 = FUN_18001db50();
          local_5b0 = 0xe0000201;
          local_5b8 = 0x18c;
          local_5a8 = pwVar4;
          FUN_180015b40(uVar3,4,&DAT_18022b360,"CModulePathResolver::GetModuleStaticIOFromXml");
        }
      }
LAB_1800c54f4:
      FUN_180104570(local_578);
LAB_1800c54fe:
      fclose(_File);
      lVar5 = param_1 + 8;
      local_590 = lVar5;
      iVar2 = _Mtx_lock(lVar5);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
      }
      lVar9 = FUN_1800ab0c0(param_1 + 0x70,param_2);
      if ((lVar9 == *(longlong *)(param_1 + 0x70)) ||
         (iVar2 = FUN_1800ab630(param_2,lVar9 + 0x20), local_598 = lVar9, iVar2 < 0)) {
        local_598 = *(longlong *)(param_1 + 0x70);
      }
      if (local_598 == *(longlong *)(param_1 + 0x70)) {
        uVar3 = FUN_1800c7140(local_1c8,local_248,local_228);
        uVar10 = FUN_1800c59d0(param_1 + 0x70,param_2);
        FUN_1800c5c10(uVar10,uVar3);
        if (0xf < local_190) {
          operator_delete((void *)CONCAT71(uStack_1a7,local_1a8));
        }
        local_190 = 0xf;
        local_198 = 0;
        local_1a8 = 0;
        if (0xf < local_1b0) {
          operator_delete(local_1c8[0]);
        }
      }
      iVar2 = _Mtx_unlock(lVar5);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
        plVar13 = (longlong *)0x0;
      }
    }
    if (0xf < local_210) {
      operator_delete((void *)CONCAT71(local_228[0]._1_7_,(undefined1)local_228[0]));
    }
    local_210 = 0xf;
    local_218 = 0;
    local_228[0]._0_1_ = 0;
    if (0xf < local_230) {
      operator_delete((void *)CONCAT71(local_248[0]._1_7_,(undefined1)local_248[0]));
    }
    local_230 = 0xf;
    local_238 = 0;
    local_248[0]._0_1_ = 0;
  }
  if (7 < local_250) {
    operator_delete((void *)CONCAT62(uStack_266,local_268));
  }
  return plVar13;
LAB_1800c5268:
  lVar5 = (**(code **)*puVar14)(puVar14);
  if (lVar5 == 0) goto code_r0x0001800c5275;
  puVar14 = *(undefined8 **)(lVar5 + 0x38);
  while ((plVar6 = plVar13, puVar14 != (undefined8 *)0x0 &&
         (plVar6 = (longlong *)(**(code **)*puVar14)(puVar14), plVar6 == (longlong *)0x0))) {
    puVar14 = (undefined8 *)puVar14[10];
  }
joined_r0x0001800c52af:
  if (plVar6 != (longlong *)0x0) {
    for (lVar5 = plVar6[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
      pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
      if ((pcVar7 == "Name") || (iVar2 = strncmp(pcVar7,"Name",0x7fffffff), iVar2 == 0)) {
        if ((lVar5 != 0) && (lVar5 = FUN_1801022b0(lVar5 + 0x20), plVar15 = plVar13, lVar5 != 0))
        goto LAB_1800c5322;
        break;
      }
    }
    goto LAB_1800c543a;
  }
  local_578[0] = tinyxml2::XMLDocument::vftable;
  FUN_180104680(local_578);
  FUN_180106020(local_2f0);
  FUN_180105ee0(local_370);
  FUN_180105da0(local_3f0);
  FUN_180105c30(local_470);
  if (local_4d0 != local_4c8) {
    operator_delete__(local_4d0);
  }
  if ((local_500 & 0x200) != 0) {
    operator_delete__(local_4f8);
  }
  local_500 = 0;
  local_4f8 = (void *)0x0;
  uStack_4f0 = 0;
  FUN_180102990(local_578);
  goto LAB_1800c54fe;
code_r0x0001800c5275:
  puVar14 = (undefined8 *)puVar14[10];
  if (puVar14 == (undefined8 *)0x0) goto LAB_1800c54f4;
  goto LAB_1800c5268;
  while (plVar15 = plVar11, plVar11 != (longlong *)0x6) {
LAB_1800c5322:
    plVar11 = (longlong *)((longlong)plVar15 + 1);
    plVar12 = plVar13;
    if (*(char *)(lVar5 + (longlong)plVar15) != *(char *)((longlong)plVar15 + 0x18022b354))
    goto LAB_1800c5350;
  }
  puVar14 = local_248;
  goto LAB_1800c536f;
  while (plVar12 = plVar15, plVar15 != (longlong *)0x7) {
LAB_1800c5350:
    plVar15 = (longlong *)((longlong)plVar12 + 1);
    if (*(char *)(lVar5 + (longlong)plVar12) != *(char *)((longlong)plVar12 + 0x18022b3b4))
    goto LAB_1800c543a;
  }
  puVar14 = local_228;
LAB_1800c536f:
  puVar14[2] = 0;
  puVar8 = puVar14;
  if (0xf < (ulonglong)puVar14[3]) {
    puVar8 = (undefined8 *)*puVar14;
  }
  *(undefined1 *)puVar8 = 0;
  FUN_180104b00(local_188);
  cVar1 = (**(code **)(*plVar6 + 0x70))(plVar6,local_188);
  pcVar7 = local_78;
  if (cVar1 != '\0') {
    uVar3 = FUN_18001f5e0(puVar14,"<ParamRoot>\n<Categorys>\n");
    plVar15 = plVar13;
    if (*pcVar7 != '\0') {
      plVar15 = (longlong *)0xffffffffffffffff;
      do {
        plVar15 = (longlong *)((longlong)plVar15 + 1);
      } while (pcVar7[(longlong)plVar15] != '\0');
    }
    uVar3 = FUN_18001f5e0(uVar3,pcVar7,plVar15);
    FUN_18001f5e0(uVar3,"</Categorys>\n</ParamRoot>\n",0x1a);
  }
  local_188[0] = tinyxml2::XMLPrinter::vftable;
  if (local_78 != local_70) {
    operator_delete__(local_78);
  }
  if (local_178 != local_170) {
    operator_delete__(local_178);
  }
LAB_1800c543a:
  puVar14 = (undefined8 *)plVar6[10];
  while ((plVar6 = plVar13, param_2 = local_598, puVar14 != (undefined8 *)0x0 &&
         (plVar6 = (longlong *)(**(code **)*puVar14)(puVar14), param_2 = local_598,
         plVar6 == (longlong *)0x0))) {
    puVar14 = (undefined8 *)puVar14[10];
  }
  goto joined_r0x0001800c52af;
}

