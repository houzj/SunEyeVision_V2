
void FUN_180725930(longlong param_1,undefined8 param_2,longlong *param_3,undefined8 param_4,
                  undefined8 *param_5)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  longlong *plVar4;
  undefined *puVar5;
  int iVar6;
  undefined *puVar7;
  undefined8 unaff_RBP;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined4 uVar11;
  undefined8 *puVar10;
  
  puVar10 = param_5;
  FUN_180724d20();
  iVar3 = (**(code **)(*param_3 + 0x28))(param_3,param_2,param_4);
  FUN_180723fb0(param_5,&UNK_1807709c4,3);
  iVar6 = 0;
  if (0 < iVar3) {
    do {
      uVar11 = (undefined4)((ulonglong)puVar10 >> 0x20);
      if (0 < iVar6) {
        FUN_180723fb0(param_5,&UNK_1807e3124,2);
      }
      puVar10 = (undefined8 *)CONCAT44(uVar11,iVar6);
      FUN_180724e40(param_1,param_2,param_3,param_4,puVar10,param_5);
      iVar6 = iVar6 + 1;
    } while (iVar6 < iVar3);
  }
  puVar5 = &UNK_1807709c8;
  if (*(char *)(param_1 + 4) == '\0') {
    puVar5 = &UNK_1807709cc;
  }
  uVar8 = 0;
  uVar9 = uVar8;
  do {
    uVar1 = uVar9 + 1;
    if (puVar5[uVar9] == '\n') {
      puVar7 = puVar5 + uVar8;
      uVar8 = (uVar9 - uVar8) + 1;
      if ((*(char *)((longlong)param_5 + 0x15) == '\0') && (uVar8 != 0)) {
        if (*(char *)((longlong)param_5 + 0x14) != '\0') {
          plVar4 = param_5 + 3;
          *(undefined1 *)((longlong)param_5 + 0x14) = 0;
          if (0xf < (ulonglong)param_5[6]) {
            plVar4 = (longlong *)*plVar4;
          }
          FUN_180727300(param_5,plVar4,param_5[5]);
          if (*(char *)((longlong)param_5 + 0x15) != '\0') goto code_r0x0001807240a0;
        }
        if ((ulonglong)(longlong)*(int *)(param_5 + 2) < uVar8) {
          do {
            func_0x000180746604(param_5[1],puVar7,(longlong)*(int *)(param_5 + 2));
            puVar7 = puVar7 + *(int *)(param_5 + 2);
            uVar8 = uVar8 - (longlong)*(int *)(param_5 + 2);
            cVar2 = (**(code **)(*(longlong *)*param_5 + 8))
                              ((longlong *)*param_5,&stack0x00000010,param_5 + 2);
            *(bool *)((longlong)param_5 + 0x15) = cVar2 == '\0';
            if (cVar2 == '\0') goto code_r0x0001807240a0;
            param_5[1] = unaff_RBP;
          } while ((ulonglong)(longlong)*(int *)(param_5 + 2) < uVar8);
        }
        func_0x000180746604(param_5[1],puVar7,uVar8);
        param_5[1] = param_5[1] + uVar8;
        *(int *)(param_5 + 2) = *(int *)(param_5 + 2) - (int)uVar8;
      }
code_r0x0001807240a0:
      *(undefined1 *)((longlong)param_5 + 0x14) = 1;
      uVar8 = uVar1;
    }
    uVar9 = uVar1;
    if (1 < uVar1) {
      uVar9 = 2 - uVar8;
      puVar5 = puVar5 + uVar8;
      if ((*(char *)((longlong)param_5 + 0x15) == '\0') && (uVar9 != 0)) {
        if (*(char *)((longlong)param_5 + 0x14) != '\0') {
          plVar4 = param_5 + 3;
          *(undefined1 *)((longlong)param_5 + 0x14) = 0;
          if (0xf < (ulonglong)param_5[6]) {
            plVar4 = (longlong *)*plVar4;
          }
          FUN_180727300(param_5,plVar4,param_5[5]);
          if (*(char *)((longlong)param_5 + 0x15) != '\0') {
            return;
          }
        }
        if ((ulonglong)(longlong)*(int *)(param_5 + 2) < uVar9) {
          do {
            func_0x000180746604(param_5[1],puVar5,(longlong)*(int *)(param_5 + 2));
            puVar5 = puVar5 + *(int *)(param_5 + 2);
            uVar9 = uVar9 - (longlong)*(int *)(param_5 + 2);
            cVar2 = (**(code **)(*(longlong *)*param_5 + 8))
                              ((longlong *)*param_5,&stack0x00000008,param_5 + 2);
            *(bool *)((longlong)param_5 + 0x15) = cVar2 == '\0';
            if (cVar2 == '\0') {
              return;
            }
            param_5[1] = unaff_RBP;
          } while ((ulonglong)(longlong)*(int *)(param_5 + 2) < uVar9);
        }
        func_0x000180746604(param_5[1],puVar5,uVar9);
        param_5[1] = param_5[1] + uVar9;
        *(int *)(param_5 + 2) = *(int *)(param_5 + 2) - (int)uVar9;
      }
      return;
    }
  } while( true );
}

