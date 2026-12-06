
undefined8 * FUN_1800f4900(undefined8 *param_1)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined1 local_30 [8];
  longlong *local_28;
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar4 = FUN_1800704c0();
  *param_1 = uVar4;
  param_1[2] = 0;
  param_1[3] = 0;
  uVar4 = FUN_1800704c0();
  param_1[2] = uVar4;
  param_1[4] = 0;
  param_1[5] = 0;
  uVar4 = FUN_1800704c0();
  param_1[4] = uVar4;
  param_1[6] = 0;
  param_1[7] = 0;
  uVar4 = FUN_1800704c0();
  param_1[6] = uVar4;
  param_1[8] = 0;
  param_1[9] = 0;
  uVar4 = FUN_1800704c0();
  param_1[8] = uVar4;
  param_1[10] = 0;
  param_1[0xb] = 0;
  uVar4 = FUN_1800704c0();
  param_1[10] = uVar4;
  param_1[0xc] = 0;
  param_1[0xd] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0xc] = uVar4;
  *(undefined4 *)(param_1 + 0xe) = 0;
  *(undefined4 *)((longlong)param_1 + 0x74) = 1;
  *(undefined4 *)(param_1 + 0x11) = 0;
  param_1[0x12] = 0;
  param_1[0x13] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0x12] = uVar4;
  param_1[0x14] = 0;
  param_1[0x15] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0x14] = uVar4;
  param_1[0x16] = 0;
  param_1[0x17] = 0;
  uVar4 = FUN_180070560();
  param_1[0x16] = uVar4;
  param_1[0x18] = 0;
  param_1[0x19] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0x18] = uVar4;
  param_1[0x1a] = 0;
  param_1[0x1b] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0x1a] = uVar4;
  param_1[0x1c] = 0;
  param_1[0x1d] = 0;
  uVar4 = FUN_180070470();
  param_1[0x1c] = uVar4;
  iVar3 = _Mtx_init(param_1 + 0x1e,0x102);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  iVar3 = _Mtx_init(param_1 + 0x1f,0x102);
  if (iVar3 != 0) {
    std::_Throw_C_error(iVar3);
  }
  *(undefined4 *)(param_1 + 0x20) = DAT_1802a6688;
  *(undefined4 *)((longlong)param_1 + 0x104) = 0xffffffff;
  param_1[0x21] = 0;
  param_1[0x22] = 0;
  uVar4 = FUN_1800704c0();
  param_1[0x21] = uVar4;
  param_1[0x26] = 0;
  param_1[0x27] = 0;
  param_1[0x28] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  uVar4 = FUN_18009b050(local_30);
  FUN_18001d870(param_1 + 0x27,uVar4);
  if (local_28 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_28 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*local_28)(local_28);
      LOCK();
      piVar1 = (int *)((longlong)local_28 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_28 + 8))(local_28);
      }
    }
  }
  plVar2 = (longlong *)param_1[0x26];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != param_1 + 0x23);
    param_1[0x26] = 0;
  }
  puVar5 = operator_new(0x20);
  if (puVar5 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar5 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,vm::FieldResult*___ptr64,std::_Pmf_wrap<class_vm::FieldResult*___ptr64_(__cdecl_CSingleModuleRst::*)(void)___ptr64,vm::FieldResult*___ptr64,CSingleModuleRst>,CSingleModuleRst*___ptr64_const>,0>,std::allocator<std::_Func_class<vm::FieldResult*___ptr64>_>,vm::FieldResult*___ptr64>
            ::vftable;
  puVar5[1] = FUN_1800f9c80;
  puVar5[2] = param_1;
  param_1[0x26] = puVar5;
  return param_1;
}

