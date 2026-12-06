
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180047590(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  DWORD DVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined1 auStack_1c8 [32];
  undefined4 local_1a8;
  undefined1 local_198 [16];
  undefined8 local_188;
  undefined8 local_180;
  undefined1 *local_178;
  longlong local_170;
  undefined8 local_168;
  undefined1 local_160;
  undefined7 uStack_15f;
  undefined8 local_150;
  ulonglong local_148;
  undefined4 local_138 [68];
  ulonglong local_28;
  
  local_168 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18001db50();
    local_1a8 = 0x726;
    FUN_180015b40(uVar5,2,"[%s@%d] Close solution begin","CControlDelegate::CloseSolution");
  }
  if (*(char *)(param_1 + 0x20) == '\0') {
    if (*(char *)(param_1 + 0x21) == '\0') {
      if (*(char *)(param_1 + 0x22) == '\0') {
        lVar1 = param_1 + 0x50;
        local_170 = lVar1;
        iVar3 = _Mtx_lock(lVar1);
        if (iVar3 != 0) {
          std::_Throw_C_error(iVar3);
        }
        *(undefined1 *)(param_1 + 0x22) = 1;
        local_138[0] = 1;
        if (PTR_FUN_1802a6258 != (undefined *)0x0) {
          (*(code *)PTR_FUN_1802a6258)(8,local_138,DAT_1802b2180);
        }
        FUN_18003bcf0(3);
        lVar6 = FUN_18008e6f0();
        if (*(HANDLE *)(lVar6 + 0x148) != (HANDLE)0x0) {
          DVar4 = WaitForSingleObject(*(HANDLE *)(lVar6 + 0x148),0xffffffff);
          if (((DVar4 != 0) && (DVar4 != 0x80)) && (DVar4 != 0x102)) {
            GetLastError();
          }
        }
        FUN_1800441e0(param_1,0xffffffff);
        FUN_180046b40();
        uVar5 = FUN_18008ecc0();
        FUN_1800b49c0(uVar5);
        uVar5 = FUN_18008ed40();
        FUN_18009d920(uVar5);
        uVar5 = FUN_18008ee80();
        FUN_1800be2d0(uVar5);
        uVar5 = FUN_18008ec80();
        FUN_1800edf80(uVar5);
        FUN_1801e5810(&DAT_1802b2178);
        FUN_18003c5a0();
        FUN_1801e5770(&DAT_1802b2178);
        uVar5 = FUN_18008e770();
        FUN_1800b71d0(uVar5);
        lVar6 = FUN_18008e730();
        iVar3 = _Mtx_lock(lVar6 + 0x130);
        if (iVar3 != 0) {
          std::_Throw_C_error(iVar3);
        }
        *(undefined8 *)(lVar6 + 0x128) = 0;
        iVar3 = _Mtx_unlock(lVar6 + 0x130);
        if (iVar3 != 0) {
          std::_Throw_C_error(iVar3);
        }
        local_148 = 0xf;
        local_150 = 0;
        local_160 = 0;
        FUN_180006300(&local_160,"#Global#",8);
        local_178 = local_198;
        local_180 = 0xf;
        local_188 = 0;
        local_198[0] = 0;
        FUN_180006470(local_198,&local_160,0,0xffffffffffffffff);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180108b00(&DAT_1802b2890,10999,local_198);
        if (0xf < local_148) {
          operator_delete((void *)CONCAT71(uStack_15f,local_160));
        }
        local_148 = 0xf;
        local_150 = 0;
        local_160 = 0;
        FUN_180006300(&local_160,"#ProcedureThatGroupBelongTo#",0x1c);
        local_178 = local_198;
        local_180 = 0xf;
        local_188 = 0;
        local_198[0] = 0;
        FUN_180006470(local_198,&local_160,0,0xffffffffffffffff);
        if ((DAT_1802b2888 & 1) == 0) {
          DAT_1802b2888 = DAT_1802b2888 | 1;
          FUN_180108350();
          atexit(thunk_FUN_180108610);
        }
        FUN_180108b00(&DAT_1802b2890,100000,local_198);
        if (0xf < local_148) {
          operator_delete((void *)CONCAT71(uStack_15f,local_160));
        }
        local_148 = 0xf;
        local_150 = 0;
        local_160 = 0;
        *(undefined1 *)(param_1 + 0x22) = 0;
        local_138[0] = 2;
        if (PTR_FUN_1802a6258 != (undefined *)0x0) {
          (*(code *)PTR_FUN_1802a6258)(8,local_138,DAT_1802b2180);
        }
        cVar2 = FUN_18001dbc0(2);
        if (cVar2 != '\0') {
          uVar5 = FUN_18001db50();
          local_1a8 = 0x75b;
          FUN_180015b40(uVar5,2,"[%s@%d] Close solution finished","CControlDelegate::CloseSolution")
          ;
        }
        iVar3 = _Mtx_unlock(lVar1);
        if (iVar3 != 0) {
          std::_Throw_C_error(iVar3);
        }
        uVar5 = 0;
      }
      else {
        cVar2 = FUN_18001dbc0(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_18001db50();
          local_1a8 = 0x736;
          FUN_180015b40(uVar5,4,"[%s@%d] Now is closing solution","CControlDelegate::CloseSolution")
          ;
        }
        uVar5 = 0xe000001d;
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_1a8 = 0x730;
        FUN_180015b40(uVar5,4,"[%s@%d] Now is saving solution","CControlDelegate::CloseSolution");
      }
      uVar5 = 0xe000000e;
    }
  }
  else {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_1a8 = 0x72a;
      FUN_180015b40(uVar5,4,"[%s@%d] Now is loading solution","CControlDelegate::CloseSolution");
    }
    uVar5 = 0xe000000d;
  }
  return uVar5;
}

