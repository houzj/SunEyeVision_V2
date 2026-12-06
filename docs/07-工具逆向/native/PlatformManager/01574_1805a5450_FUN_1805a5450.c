
int FUN_1805a5450(longlong *param_1,longlong *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined *puStackX_8;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar9;
  undefined8 uVar10;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  uVar10 = 0xfffffffffffffffe;
  iVar4 = FUN_1805a5240(param_1,*(undefined4 *)((longlong)param_1 + 0x15c));
  cVar3 = FUN_18057a5b0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807cd7c0,&UNK_1807cd740,0x6a,
                  *(undefined4 *)((longlong)param_1 + 0x15c),CONCAT44(uVar9,iVar4),param_3[10],
                  uVar10);
  }
  if (param_3[10] + iVar4 < 4) {
    puVar6 = (undefined8 *)FUN_1805a1a20(param_3[10] + iVar4,0,0);
    iVar4 = FUN_180594870();
    if ((iVar4 == 0) && ((int)param_1[0x1d] == 1)) {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,2,&UNK_1807cd840,&UNK_1807cd740,0x7e);
      }
      plVar7 = *(longlong **)*param_2;
      if (plVar7 != (longlong *)*param_2) {
        do {
          uVar10 = (**(code **)(*param_1 + 0x60))(param_1);
          cVar3 = FUN_1806982f0(uVar10,*(undefined4 *)((longlong)plVar7 + 0x24));
          if (cVar3 != '\0') {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar10 = FUN_18057a310();
              FUN_18057a4b0(uVar10,4,&UNK_1807cbe40,&UNK_1807cd740,0x85,
                            *(undefined4 *)((longlong)plVar7 + 0x24));
            }
            iVar4 = -0x1ffffce9;
            goto code_r0x0001805a56e3;
          }
          plVar7 = (longlong *)*plVar7;
        } while (plVar7 != (longlong *)*param_2);
      }
      puStackX_8 = &UNK_1807ea4f0;
      uVar10 = 1;
      iVar4 = (int)param_1[0x2b];
      if (*(int *)((longlong)param_1 + 0x15c) - 21000U < 999) {
        uVar10 = 0x14;
        iVar4 = *(int *)((longlong)param_1 + 0x15c);
      }
      param_2 = (longlong *)*param_2;
      plVar7 = (longlong *)*param_2;
      if (plVar7 != param_2) {
        do {
          if (*param_3 == *(int *)((longlong)plVar7 + 0x24)) {
            cVar3 = FUN_18069cab0(&puStackX_8,uVar10,iVar4,plVar7 + 9);
            if (cVar3 != '\0') {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                plVar8 = plVar7 + 9;
                if (0xf < (ulonglong)plVar7[0xc]) {
                  plVar8 = (longlong *)*plVar8;
                }
                uVar10 = FUN_18057a310();
                FUN_18057a4b0(uVar10,4,&UNK_1807cd808,&UNK_1807cd740,0x9a,*param_3,plVar8,iVar4);
              }
              iVar4 = -0x1ffffcd9;
              goto code_r0x0001805a56d4;
            }
            break;
          }
          plVar7 = (longlong *)*plVar7;
        } while (plVar7 != param_2);
      }
      iVar4 = 0;
code_r0x0001805a56d4:
      puStackX_8 = &UNK_1807ea080;
    }
code_r0x0001805a56e3:
    puVar1 = (undefined8 *)*puVar6;
    *puVar6 = puVar6;
    puVar6[1] = puVar6;
    while (puVar1 != puVar6) {
      puVar2 = (undefined8 *)*puVar1;
      FUN_18059dba0(puVar1 + 2);
      __3_YAXPEAX_Z(puVar1);
      puVar1 = puVar2;
    }
    __3_YAXPEAX_Z(puVar6);
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,4,&UNK_1807cd790,&UNK_1807cd740,0x6d);
    }
    iVar4 = -0x1ffffcdb;
  }
  return iVar4;
}

