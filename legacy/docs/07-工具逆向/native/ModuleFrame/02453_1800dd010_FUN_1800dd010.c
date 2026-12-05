
int FUN_1800dd010(longlong param_1,char param_2,int param_3,longlong param_4,undefined8 param_5,
                 undefined1 param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  BOOL BVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar9;
  int local_98;
  undefined8 local_80;
  undefined8 uStack_78;
  undefined1 local_70 [24];
  undefined8 *local_58;
  undefined1 local_50 [24];
  undefined8 *local_38;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  iVar5 = _Mtx_lock(param_1 + 0x100);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  if ((DAT_1802a66bc < 2) || (*(char *)(param_1 + 0xe8) == '\0')) {
    if (*(char *)(param_1 + 0x7c) == '\0') {
      if (DAT_1802a6690 == 0) {
        cVar4 = FUN_1800dd590(param_1);
        if (cVar4 == '\0') {
          local_98 = FUN_1800de9b0(param_1);
          if (local_98 == 0) {
            uVar7 = FUN_18008e6b0();
            local_98 = FUN_180058190(uVar7);
            if (local_98 == 0) {
              *(undefined1 *)(param_1 + 0xe9) = 1;
              *(char *)(param_1 + 0x7c) = param_2;
              if ((param_2 != '\0') && (0 < param_3)) {
                *(int *)(param_1 + 0x78) = param_3;
              }
              if (param_1 + 0xa8 != param_4) {
                FUN_180006470(param_1 + 0xa8,param_4,0,0xffffffffffffffff);
              }
              *(undefined1 *)(param_1 + 0x128) = 0;
              *(undefined4 *)(param_1 + 300) = 0;
              *(undefined8 *)(param_1 + 0x1a0) = param_5;
              *(undefined1 *)(param_1 + 0x1e0) = param_6;
              local_98 = FUN_1800e2ab0(param_1);
              if (local_98 == 0) {
                BVar6 = ResetEvent(*(HANDLE *)(param_1 + 0x80));
                if (BVar6 == 0) {
                  GetLastError();
                }
                BVar6 = ResetEvent(*(HANDLE *)(param_1 + 0x88));
                if (BVar6 == 0) {
                  GetLastError();
                }
                BVar6 = ResetEvent(*(HANDLE *)(param_1 + 0x90));
                if (BVar6 == 0) {
                  GetLastError();
                }
                if (param_2 == '\0') {
                  uVar9 = *(undefined4 *)(param_1 + 0x50);
                  uVar7 = FUN_18008f160();
                  FUN_1800efad0(uVar7,uVar9);
                  FUN_1800efb90(uVar7,uVar9);
                  FUN_1800e03c0(param_1);
                }
                cVar4 = FUN_1800e2250(*(undefined4 *)(param_1 + 0x50));
                if (cVar4 == '\0') {
                  local_80 = FUN_1800dd6c0;
                  uStack_78 = (longlong *)((ulonglong)uStack_78._4_4_ << 0x20);
                  local_38 = (undefined8 *)0x0;
                  puVar8 = operator_new(0x28);
                  if (puVar8 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
                    std::_Xbad_alloc();
                  }
                  *puVar8 = std::
                            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CProcedure::*)(void)___ptr64,int,CProcedure>,CProcedure*___ptr64_const>,0>,std::allocator<std::_Func_class<int>_>,int>
                            ::vftable;
                  *(undefined4 *)(puVar8 + 1) = (undefined4)local_80;
                  *(undefined4 *)((longlong)puVar8 + 0xc) = local_80._4_4_;
                  *(undefined4 *)(puVar8 + 2) = (undefined4)uStack_78;
                  *(uint *)((longlong)puVar8 + 0x14) = uStack_78._4_4_;
                  puVar8[3] = param_1;
                  local_38 = puVar8;
                  uVar7 = FUN_18008e730();
                  FUN_18015aed0(uVar7,local_50,1);
                }
                else {
                  local_80 = FUN_1800dd6c0;
                  uStack_78 = (longlong *)((ulonglong)uStack_78._4_4_ << 0x20);
                  local_58 = (undefined8 *)0x0;
                  puVar8 = operator_new(0x28);
                  if (puVar8 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
                    std::_Xbad_alloc();
                  }
                  *puVar8 = std::
                            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CProcedure::*)(void)___ptr64,int,CProcedure>,CProcedure*___ptr64_const>,0>,std::allocator<std::_Func_class<int>_>,int>
                            ::vftable;
                  *(undefined4 *)(puVar8 + 1) = (undefined4)local_80;
                  *(undefined4 *)((longlong)puVar8 + 0xc) = local_80._4_4_;
                  *(undefined4 *)(puVar8 + 2) = (undefined4)uStack_78;
                  *(uint *)((longlong)puVar8 + 0x14) = uStack_78._4_4_;
                  puVar8[3] = param_1;
                  local_58 = puVar8;
                  uVar7 = FUN_18008e730();
                  FUN_18015aed0(uVar7,local_70,2);
                }
              }
              else {
                *(undefined1 *)(param_1 + 0xe9) = 0;
              }
            }
          }
        }
        else {
          local_98 = -0x1ffffd00;
          if ((DAT_1802b229e == '\0') || (*(char *)(param_1 + 400) == '\0')) {
            uVar7 = FUN_18008eb40();
            FUN_1800d90c0(uVar7,*(undefined4 *)(param_1 + 0x50));
          }
          else {
            local_80 = (code *)0x0;
            uStack_78 = (longlong *)0x0;
            uVar7 = FUN_18008ef00();
            local_98 = FUN_1800e8a50(uVar7,*(undefined4 *)(param_1 + 0x50),&local_80);
            if (local_98 == 0) {
              *(undefined8 *)(local_80 + 0x1a0) = param_5;
              local_98 = FUN_1800dd010(local_80,param_2,param_3,param_4,param_6,0);
            }
            plVar3 = uStack_78;
            if (uStack_78 != (longlong *)0x0) {
              LOCK();
              plVar1 = uStack_78 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*uStack_78)(uStack_78);
                LOCK();
                piVar2 = (int *)((longlong)plVar3 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*uStack_78 + 8))();
                }
              }
            }
          }
        }
      }
      else {
        cVar4 = FUN_18001dbc0(4);
        if (cVar4 != '\0') {
          uVar7 = FUN_18001db50();
          FUN_180015b40(uVar7,4,"[%s@%d] Watch dog status is in error state, cant not run procedure"
                        ,"CProcedure::StartRun",CONCAT44(uVar9,0xb1));
        }
        local_98 = -0x1ffff900;
      }
    }
    else {
      local_98 = -0x1ffffcef;
    }
  }
  else {
    local_98 = -0x1ffffce3;
  }
  iVar5 = _Mtx_unlock(param_1 + 0x100);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return local_98;
}

