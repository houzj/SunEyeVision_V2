
void FUN_180723fb0(undefined8 *param_1,longlong param_2,ulonglong param_3,undefined8 param_4)

{
  ulonglong uVar1;
  char cVar2;
  longlong *plVar3;
  undefined8 unaff_RBP;
  longlong lVar4;
  undefined8 unaff_RDI;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined8 in_stack_00000008;
  undefined8 uStackX_10;
  
  uVar6 = 0;
  uVar5 = uVar6;
  if (param_3 != 0) {
    do {
      uVar1 = uVar5 + 1;
      if (*(char *)(param_2 + uVar5) == '\n') {
        lVar4 = uVar6 + param_2;
        uVar6 = (uVar5 - uVar6) + 1;
        if ((*(char *)((longlong)param_1 + 0x15) == '\0') && (uVar6 != 0)) {
          if (*(char *)((longlong)param_1 + 0x14) != '\0') {
            plVar3 = param_1 + 3;
            *(undefined1 *)((longlong)param_1 + 0x14) = 0;
            if (0xf < (ulonglong)param_1[6]) {
              plVar3 = (longlong *)*plVar3;
            }
            FUN_180727300(param_1,plVar3,param_1[5]);
            if (*(char *)((longlong)param_1 + 0x15) != '\0') goto code_r0x0001807240a0;
          }
          if ((ulonglong)(longlong)*(int *)(param_1 + 2) < uVar6) {
            do {
              func_0x000180746604(param_1[1],lVar4,(longlong)*(int *)(param_1 + 2));
              lVar4 = lVar4 + *(int *)(param_1 + 2);
              uVar6 = uVar6 - (longlong)*(int *)(param_1 + 2);
              cVar2 = (**(code **)(*(longlong *)*param_1 + 8))
                                ((longlong *)*param_1,&uStackX_10,param_1 + 2);
              *(bool *)((longlong)param_1 + 0x15) = cVar2 == '\0';
              if (cVar2 == '\0') goto code_r0x0001807240a0;
              param_1[1] = uStackX_10;
            } while ((ulonglong)(longlong)*(int *)(param_1 + 2) < uVar6);
          }
          func_0x000180746604(param_1[1],lVar4,uVar6);
          param_1[1] = param_1[1] + uVar6;
          *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - (int)uVar6;
        }
code_r0x0001807240a0:
        *(undefined1 *)((longlong)param_1 + 0x14) = 1;
        uVar6 = uVar1;
      }
      uVar5 = uVar1;
      in_stack_00000008 = unaff_RBP;
    } while (uVar1 < param_3);
  }
  param_3 = param_3 - uVar6;
  param_2 = uVar6 + param_2;
  if ((*(char *)((longlong)param_1 + 0x15) == '\0') && (param_3 != 0)) {
    if (*(char *)((longlong)param_1 + 0x14) != '\0') {
      plVar3 = param_1 + 3;
      *(undefined1 *)((longlong)param_1 + 0x14) = 0;
      if (0xf < (ulonglong)param_1[6]) {
        plVar3 = (longlong *)*plVar3;
      }
      FUN_180727300(param_1,plVar3,param_1[5],param_4,unaff_RDI);
      if (*(char *)((longlong)param_1 + 0x15) != '\0') {
        return;
      }
    }
    if ((ulonglong)(longlong)*(int *)(param_1 + 2) < param_3) {
      do {
        func_0x000180746604(param_1[1],param_2,(longlong)*(int *)(param_1 + 2));
        param_2 = param_2 + *(int *)(param_1 + 2);
        param_3 = param_3 - (longlong)*(int *)(param_1 + 2);
        cVar2 = (**(code **)(*(longlong *)*param_1 + 8))
                          ((longlong *)*param_1,&stack0x00000008,param_1 + 2);
        *(bool *)((longlong)param_1 + 0x15) = cVar2 == '\0';
        if (cVar2 == '\0') {
          return;
        }
        param_1[1] = in_stack_00000008;
      } while ((ulonglong)(longlong)*(int *)(param_1 + 2) < param_3);
    }
    func_0x000180746604(param_1[1],param_2,param_3);
    param_1[1] = param_1[1] + param_3;
    *(int *)(param_1 + 2) = *(int *)(param_1 + 2) - (int)param_3;
  }
  return;
}

