
undefined8 FUN_1800b9340(longlong param_1,void *param_2)

{
  longlong lVar1;
  char cVar2;
  void *pvVar3;
  undefined8 uVar4;
  void *_Dst;
  rsize_t _DstSize;
  void *pvVar5;
  void *pvVar6;
  uint uVar7;
  
  pvVar6 = (void *)0x0;
  if (*(longlong *)(param_1 + 0x148) == 0) {
    pvVar3 = (void *)FUN_1801e90b0(0x61118);
    pvVar5 = pvVar6;
    if (pvVar3 != (void *)0x0) {
      memset(pvVar3,0,0x61118);
      pvVar5 = pvVar3;
    }
    *(void **)(param_1 + 0x148) = pvVar5;
    if (pvVar5 == (void *)0x0) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Module[%d] allocate memory fail",
                      "CModuleNode::SetModuleDataCache",0xde,*(undefined4 *)(param_1 + 0x2c));
      }
      return 0xe0000002;
    }
  }
  else {
    cVar2 = FUN_18001dbc0(3);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,3,"[%s@%d] Module[%d] ModuleDataCache isn\'t null",
                    "CModuleNode::SetModuleDataCache",0xe4,*(undefined4 *)(param_1 + 0x2c));
    }
  }
  memcpy_s(*(void **)(param_1 + 0x148),0x61118,param_2,0x61118);
  pvVar5 = pvVar6;
  if (0 < *(int *)(*(longlong *)(param_1 + 0x148) + 0x58490)) {
    do {
      lVar1 = *(longlong *)(param_1 + 0x148);
      pvVar3 = *(void **)((longlong)pvVar6 + lVar1 + 0x585a0);
      if (pvVar3 != (void *)0x0) {
        _Dst = (void *)thunk_FUN_1801e90b0((longlong)*(int *)((longlong)pvVar6 + lVar1 + 0x585a8),
                                           &DAT_1802b1a11);
        *(void **)((longlong)pvVar6 + lVar1 + 0x585a0) = _Dst;
        if (_Dst == (void *)0x0) {
          cVar2 = FUN_18001dbc0(4);
          if (cVar2 != '\0') {
            uVar4 = FUN_18001db50();
            FUN_180015b40(uVar4,4,"[%s@%d] Module[%d] allocate memory fail",
                          "CModuleNode::SetModuleDataCache",0xf3,*(undefined4 *)(param_1 + 0x2c));
          }
          FUN_1800b9910(param_1);
          return 0xe0000002;
        }
        _DstSize = (rsize_t)*(int *)((longlong)pvVar6 + lVar1 + 0x585a8);
        memcpy_s(_Dst,_DstSize,pvVar3,_DstSize);
      }
      uVar7 = (int)pvVar5 + 1;
      pvVar6 = (void *)((longlong)pvVar6 + 0x118);
      pvVar5 = (void *)(ulonglong)uVar7;
    } while ((int)uVar7 < *(int *)(*(longlong *)(param_1 + 0x148) + 0x58490));
  }
  return 0;
}

