
undefined8 FUN_1800e20b0(longlong param_1,char *param_2,void *param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  void *pvVar5;
  __uint64 _Size;
  undefined8 uVar6;
  undefined1 local_48;
  undefined8 local_38;
  longlong *plStack_30;
  undefined8 local_28;
  longlong *plStack_20;
  
  _Size = (__uint64)param_4;
  uVar6 = 0;
  iVar4 = _stricmp(param_2,"DynamicInData");
  if (iVar4 == 0) {
    if (0 < param_4) {
      *(int *)(param_1 + 0x220) = param_4;
      pvVar5 = operator_new(_Size);
      local_38 = 0;
      plStack_30 = (longlong *)0x0;
      FUN_180071f20(&local_38,pvVar5,local_48);
      FUN_18001d870(param_1 + 0x210,&local_38);
      plVar3 = plStack_30;
      if (plStack_30 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_30 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_30)(plStack_30);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_30 + 8))();
          }
        }
      }
      memcpy(*(void **)(param_1 + 0x210),param_3,_Size);
    }
  }
  else {
    iVar4 = _stricmp(param_2,"DynamicOutData");
    if (iVar4 == 0) {
      if (0 < param_4) {
        *(int *)(param_1 + 0x238) = param_4;
        pvVar5 = operator_new(_Size);
        local_28 = 0;
        plStack_20 = (longlong *)0x0;
        FUN_180071f20(&local_28,pvVar5,local_48);
        FUN_18001d870(param_1 + 0x228,&local_28);
        plVar3 = plStack_20;
        if (plStack_20 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_20 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plStack_20)(plStack_20);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_20 + 8))();
            }
          }
        }
        memcpy(*(void **)(param_1 + 0x228),param_3,_Size);
        uVar6 = 0;
      }
    }
    else {
      uVar6 = 0xe0000001;
    }
  }
  return uVar6;
}

