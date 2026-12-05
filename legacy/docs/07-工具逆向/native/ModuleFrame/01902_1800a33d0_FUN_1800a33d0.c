
undefined8 FUN_1800a33d0(longlong param_1,char *param_2,char *param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  void *pvVar5;
  undefined8 uVar6;
  __uint64 _Size;
  undefined1 local_res10;
  undefined8 local_40;
  longlong *plStack_38;
  undefined8 local_30;
  longlong *plStack_28;
  undefined8 uVar7;
  
  _Size = (__uint64)param_4;
  if (((param_2 == (char *)0x0) || (param_3 == (char *)0x0)) || (param_4 < 1)) {
    uVar6 = 0xe0000001;
  }
  else {
    uVar7 = 0;
    uVar6 = 0;
    iVar4 = _stricmp(param_2,"LoopTimeGap");
    if (iVar4 == 0) {
      iVar4 = atoi(param_3);
      *(int *)(param_1 + 0x228) = iVar4;
      uVar6 = uVar7;
    }
    else {
      iVar4 = _stricmp(param_2,"DataType");
      if (iVar4 == 0) {
        iVar4 = atoi(param_3);
        *(int *)(param_1 + 0x248) = iVar4;
        uVar6 = uVar7;
      }
      else {
        iVar4 = _stricmp(param_2,"CmpType");
        if (iVar4 == 0) {
          iVar4 = atoi(param_3);
          *(int *)(param_1 + 0x24c) = iVar4;
          uVar6 = uVar7;
        }
        else {
          iVar4 = _stricmp(param_2,"EnableBreak");
          if (iVar4 == 0) {
            iVar4 = _stricmp(param_3,"true");
            *(bool *)(param_1 + 0x250) = iVar4 == 0;
          }
          else {
            iVar4 = _stricmp(param_2,"EnableLoop");
            if (iVar4 == 0) {
              iVar4 = _stricmp(param_3,"true");
              *(bool *)(param_1 + 0x230) = iVar4 == 0;
            }
            else {
              iVar4 = _stricmp(param_2,"LoopStep");
              if (iVar4 == 0) {
                iVar4 = atoi(param_3);
                if (iVar4 == 0) {
                  uVar6 = 0xe0000001;
                }
                else {
                  *(int *)(param_1 + 0x234) = iVar4;
                }
              }
              else {
                iVar4 = _stricmp(param_2,"DynamicInData");
                if (iVar4 == 0) {
                  *(int *)(param_1 + 0x1d0) = param_4;
                  pvVar5 = operator_new(_Size);
                  local_40 = 0;
                  plStack_38 = (longlong *)0x0;
                  FUN_180071f20(&local_40,pvVar5,local_res10);
                  FUN_18001d870((undefined8 *)(param_1 + 0x1c0),&local_40);
                  plVar3 = plStack_38;
                  if (plStack_38 != (longlong *)0x0) {
                    LOCK();
                    plVar1 = plStack_38 + 1;
                    *(int *)plVar1 = (int)*plVar1 + -1;
                    UNLOCK();
                    if ((int)*plVar1 == 0) {
                      (**(code **)*plStack_38)(plStack_38);
                      LOCK();
                      piVar2 = (int *)((longlong)plVar3 + 0xc);
                      *piVar2 = *piVar2 + -1;
                      UNLOCK();
                      if (*piVar2 == 0) {
                        (**(code **)(*plStack_38 + 8))();
                      }
                    }
                  }
                  memcpy(*(void **)(param_1 + 0x1c0),param_3,_Size);
                }
                else {
                  iVar4 = _stricmp(param_2,"DynamicOutData");
                  if (iVar4 == 0) {
                    *(int *)(param_1 + 0x1e8) = param_4;
                    pvVar5 = operator_new(_Size);
                    local_30 = 0;
                    plStack_28 = (longlong *)0x0;
                    FUN_180071f20(&local_30,pvVar5,local_res10);
                    FUN_18001d870((undefined8 *)(param_1 + 0x1d8),&local_30);
                    plVar3 = plStack_28;
                    if (plStack_28 != (longlong *)0x0) {
                      LOCK();
                      plVar1 = plStack_28 + 1;
                      *(int *)plVar1 = (int)*plVar1 + -1;
                      UNLOCK();
                      if ((int)*plVar1 == 0) {
                        (**(code **)*plStack_28)(plStack_28);
                        LOCK();
                        piVar2 = (int *)((longlong)plVar3 + 0xc);
                        *piVar2 = *piVar2 + -1;
                        UNLOCK();
                        if (*piVar2 == 0) {
                          (**(code **)(*plStack_28 + 8))();
                        }
                      }
                    }
                    memcpy(*(void **)(param_1 + 0x1d8),param_3,_Size);
                  }
                  else {
                    uVar6 = 0xe000030d;
                  }
                }
              }
            }
          }
        }
      }
    }
  }
  return uVar6;
}

