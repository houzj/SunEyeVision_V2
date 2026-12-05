
undefined8 FUN_1800e3100(longlong *param_1)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  int *piVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  int iVar8;
  int *piVar9;
  int local_res8 [2];
  undefined1 *local_res10;
  undefined8 in_stack_ffffffffffffff78;
  undefined4 uVar11;
  undefined8 uVar10;
  undefined1 local_60 [24];
  undefined8 *local_48;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff78 >> 0x20);
  if (*param_1 == 0) {
    return 0;
  }
  piVar4 = (int *)thunk_FUN_1801e90b0(0x100,&DAT_1802b1a11);
  if (piVar4 == (int *)0x0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 == '\0') {
      return 0xe0000003;
    }
    uVar5 = FUN_18001db50();
    uVar10 = CONCAT44(uVar11,0x23);
LAB_1800e3160:
    FUN_180015b40(uVar5,4,"[%s@%d] Alloc memory fail","CProcedureCommHandler::PerpareDelayTask",
                  uVar10);
    return 0xe0000003;
  }
  iVar8 = 0;
  local_res8[0] = 0;
  piVar9 = local_res8;
  iVar3 = (**(code **)(*(longlong *)*param_1 + 0x10))
                    ((longlong *)*param_1,"GetTimerItems",piVar4,0x100,piVar9);
  uVar11 = (undefined4)((ulonglong)piVar9 >> 0x20);
  if (iVar3 == -0x1fffffee) {
    operator_delete__(piVar4);
    iVar3 = local_res8[0];
    piVar4 = (int *)thunk_FUN_1801e90b0((longlong)local_res8[0],&DAT_1802b1a11);
    if (piVar4 == (int *)0x0) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 == '\0') {
        return 0xe0000003;
      }
      uVar5 = FUN_18001db50();
      uVar10 = CONCAT44(uVar11,0x36);
      goto LAB_1800e3160;
    }
    iVar3 = (**(code **)(*(longlong *)*param_1 + 0x10))
                      ((longlong *)*param_1,"GetTimerItems",piVar4,iVar3,local_res8);
  }
  if ((iVar3 == 0) && (0 < *piVar4)) {
    local_res10 = local_60;
    piVar9 = piVar4 + 1;
    do {
      iVar3 = *piVar9;
      local_48 = (undefined8 *)0x0;
      puVar6 = operator_new(0x28);
      if (puVar6 == (undefined8 *)0x0) {
LAB_1800e3331:
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      *puVar6 = std::
                _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CProcedureCommHandler::*)(int)___ptr64,int,CProcedureCommHandler,int>,CProcedureCommHandler*___ptr64_const,int&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
                ::vftable;
      puVar6[1] = FUN_1800e37f0;
      *(int *)(puVar6 + 2) = iVar3;
      puVar6[3] = param_1;
      local_48 = puVar6;
      if ((DAT_1802b4230 & 1) == 0) {
        DAT_1802b4230 = DAT_1802b4230 | 1;
        FUN_18007fb80();
        atexit(thunk_FUN_18007fd40);
      }
      FUN_180080cd0(&DAT_1802b4240,piVar9[1],local_60);
      lVar1 = param_1[1];
      lVar7 = FUN_1800e3880();
      if (param_1[2] == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        goto LAB_1800e3331;
      }
      param_1[2] = param_1[2] + 1;
      *(longlong *)(lVar1 + 8) = lVar7;
      **(longlong **)(lVar7 + 8) = lVar7;
      iVar8 = iVar8 + 1;
      piVar9 = piVar9 + 2;
    } while (iVar8 < *piVar4);
  }
  operator_delete__(piVar4);
  return 0;
}

