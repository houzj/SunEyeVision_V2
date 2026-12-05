
undefined4 FUN_1800de110(longlong param_1,undefined4 param_2,undefined1 param_3,char param_4)

{
  int *piVar1;
  undefined8 uVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  longlong local_78;
  longlong *local_70;
  undefined8 local_68;
  undefined8 uStack_60;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined8 uStack_50;
  longlong local_48;
  undefined1 local_40 [24];
  undefined8 *local_28;
  
  uVar9 = 0xfffffffffffffffe;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010aa90(&DAT_1802b2890,&local_78,param_2);
  lVar8 = local_78;
  if (local_78 == 0) {
    uVar5 = 0xe0000302;
    plVar7 = local_70;
  }
  else {
    uVar2 = *(undefined8 *)(local_78 + 0xf8);
    if ((param_4 == '\0') ||
       ((cVar4 = FUN_1800dd590(param_1), cVar4 == '\0' && (*(char *)(lVar8 + 0x130) == '\0')))) {
      *(undefined1 *)(param_1 + 0x1a8) = 1;
      puVar10 = local_40;
      local_28 = (undefined8 *)0x0;
      local_58 = param_2;
      uStack_50 = uVar2;
      local_48 = param_1;
      puVar6 = operator_new(0x28);
      plVar7 = local_70;
      if (puVar6 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      *puVar6 = std::
                _Func_impl<std::_Callable_obj<<lambda_9302fde42982d3f7d65f2747840644d0>,0>,std::allocator<std::_Func_class<int>_>,int>
                ::vftable;
      puVar6[1] = CONCAT44(uStack_54,local_58);
      puVar6[2] = uStack_50;
      puVar6[3] = local_48;
      local_68 = 0;
      uStack_60 = 0;
      if (local_70 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_70 + 1) = (int)local_70[1] + 1;
        UNLOCK();
        lVar8 = local_78;
      }
      local_28 = puVar6;
      FUN_180015c40(&local_68,lVar8,local_70);
      uVar5 = FUN_180100e60(param_1 + 200,&local_68,param_3,local_40,uVar9,puVar10);
    }
    else {
      uVar5 = 0xe0000300;
      plVar7 = local_70;
    }
  }
  plVar3 = local_70;
  if (plVar7 != (longlong *)0x0) {
    LOCK();
    plVar7 = plVar7 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_70)(local_70);
      LOCK();
      piVar1 = (int *)((longlong)plVar3 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_70 + 8))();
      }
    }
  }
  return uVar5;
}

