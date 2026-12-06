
void FUN_1801d24c0(undefined8 *param_1,longlong param_2,ulonglong param_3)

{
  ulonglong uVar1;
  char cVar2;
  ulonglong uVar3;
  longlong *plVar4;
  void *_Src;
  ulonglong uVar5;
  size_t _Size;
  undefined8 local_res10;
  
  uVar3 = 0;
  uVar5 = uVar3;
  if (param_3 != 0) {
    do {
      uVar1 = uVar5 + 1;
      if (*(char *)(param_2 + uVar5) == '\n') {
        _Src = (void *)(uVar3 + param_2);
        _Size = (uVar5 - uVar3) + 1;
        if ((*(char *)((longlong)param_1 + 0x15) == '\0') && (_Size != 0)) {
          if (*(char *)((longlong)param_1 + 0x14) != '\0') {
            plVar4 = param_1 + 3;
            *(undefined1 *)((longlong)param_1 + 0x14) = 0;
            if (0xf < (ulonglong)param_1[6]) {
              plVar4 = (longlong *)*plVar4;
            }
            FUN_1801d5810(param_1,plVar4,param_1[5]);
            if (*(char *)((longlong)param_1 + 0x15) != '\0') goto LAB_1801d25b0;
          }
          if ((ulonglong)(longlong)*(int *)(param_1 + 2) < _Size) {
            do {
              memcpy((void *)param_1[1],_Src,(longlong)*(int *)(param_1 + 2));
              _Src = (void *)((longlong)_Src + (longlong)*(int *)(param_1 + 2));
              _Size = _Size - (longlong)*(int *)(param_1 + 2);
              cVar2 = (**(code **)(*(longlong *)*param_1 + 8))
                                ((longlong *)*param_1,&local_res10,param_1 + 2);
              *(bool *)((longlong)param_1 + 0x15) = cVar2 == '\0';
              if (cVar2 == '\0') goto LAB_1801d25b0;
              param_1[1] = local_res10;
            } while ((ulonglong)(longlong)*(int *)(param_1 + 2) < _Size);
          }
          memcpy((void *)param_1[1],_Src,_Size);
          param_1[1] = param_1[1] + _Size;
          *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - (int)_Size;
        }
LAB_1801d25b0:
        *(undefined1 *)((longlong)param_1 + 0x14) = 1;
        uVar3 = uVar1;
      }
      uVar5 = uVar1;
    } while (uVar1 < param_3);
  }
  FUN_1801d5810(param_1,uVar3 + param_2,param_3 - uVar3);
  return;
}

