
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014eaa0(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  short sVar1;
  int iVar2;
  short *psVar3;
  undefined *puVar4;
  char cVar5;
  longlong lVar6;
  uint uVar7;
  uint uVar8;
  undefined1 auStack_2e8 [32];
  undefined1 local_2c8;
  char local_2c7;
  undefined8 local_2c0;
  undefined *local_2b8;
  longlong local_2b0;
  undefined4 local_2a8;
  undefined4 uStack_2a4;
  undefined ***pppuStack_2a0;
  undefined4 local_298;
  char local_294;
  undefined4 local_290;
  undefined4 uStack_28c;
  undefined4 uStack_288;
  undefined4 uStack_284;
  undefined1 uStack_280;
  undefined1 uStack_27f;
  undefined2 uStack_27e;
  undefined8 local_278;
  undefined **local_268;
  undefined1 *local_260;
  longlong local_258;
  undefined8 local_250;
  undefined1 local_248 [512];
  ulonglong local_48;
  
  uVar8 = (uint)((ulonglong)param_2 >> 0x20);
  uVar7 = (uint)param_2;
  local_278 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_2e8;
  local_2c8 = *(undefined1 *)((longlong)param_3 + 0x11);
  local_2c7 = '\0';
  FUN_18001b560(local_2c8,&local_2c8);
  cVar5 = '\0';
  iVar2 = _ldsign(uVar7);
  if (iVar2 == 0) {
    if (((*(byte *)(param_3 + 2) & 1) != 0) && (cVar5 = ' ', (*(byte *)(param_3 + 2) & 2) != 0)) {
      cVar5 = '+';
    }
  }
  else {
    cVar5 = '-';
    uVar7 = uVar7 ^ _DAT_18023a7c0;
    uVar8 = uVar8 ^ _UNK_18023a7c4;
  }
  local_2a8 = *(undefined4 *)param_3;
  uStack_2a4 = *(undefined4 *)((longlong)param_3 + 4);
  pppuStack_2a0 = (undefined ***)param_3[1];
  local_298 = *(undefined4 *)(param_3 + 2);
  local_2c0 = CONCAT44(uVar8,uVar7);
  local_2b0 = param_1;
  local_294 = cVar5;
  sVar1 = _ldtest(&local_2c0);
  if (sVar1 == 2) {
    puVar4 = &DAT_18021cdb0;
    local_2b8 = &DAT_18021cdb4;
  }
  else {
    local_2c0 = CONCAT44(uVar8,uVar7);
    sVar1 = _ldtest(&local_2c0);
    if (sVar1 != 1) {
      local_258 = 0;
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      local_260 = local_248;
      local_250 = 500;
      local_290 = *(undefined4 *)param_3;
      uStack_28c = *(undefined4 *)((longlong)param_3 + 4);
      uStack_288 = *(undefined4 *)(param_3 + 1);
      uStack_284 = *(undefined4 *)((longlong)param_3 + 0xc);
      uStack_280 = (undefined1)*(undefined4 *)(param_3 + 2);
      uStack_27e = (undefined2)((uint)*(undefined4 *)(param_3 + 2) >> 0x10);
      uStack_27f = local_2c8;
      FUN_18001b9b0(uVar7,&local_268,
                    CONCAT26(uStack_27e,CONCAT15(local_2c8,*(undefined5 *)((longlong)param_3 + 0xc))
                            ));
      lVar6 = local_258;
      local_2c0 = *param_3;
      iVar2 = *(int *)(param_3 + 1);
      if (iVar2 == 4) {
        if (cVar5 != '\0') {
          psVar3 = (short *)FUN_18014f850(param_1,1);
          *psVar3 = (short)cVar5;
          cVar5 = '\0';
          if ((int)local_2c0 != 0) {
            local_2c0 = CONCAT44(local_2c0._4_4_,(int)local_2c0 + -1);
          }
        }
        local_2b8 = (undefined *)CONCAT44(local_2b8._4_4_,2);
      }
      else {
        if (iVar2 == 0) {
          iVar2 = 2;
        }
        local_2b8 = (undefined *)CONCAT44(local_2b8._4_4_,iVar2);
        if (cVar5 != '\0') {
          lVar6 = local_258 + 1;
        }
      }
      local_2a8 = CONCAT31(local_2a8._1_3_,cVar5);
      pppuStack_2a0 = &local_268;
      local_2b0 = lVar6;
      FUN_18014e900(param_1,&local_2c0,&local_2b0);
      local_268 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
      if (local_260 == local_248) {
        return;
      }
      operator_delete(local_260);
      return;
    }
    puVar4 = &DAT_18021cdb8;
    local_2b8 = &DAT_18021cdbc;
  }
  local_2c0 = CONCAT71(local_2c0._1_7_,cVar5);
  if (local_2c7 != '\0') {
    local_2b8 = puVar4;
  }
  FUN_18014e6f0(param_1,&local_2a8,&local_2c0);
  return;
}

