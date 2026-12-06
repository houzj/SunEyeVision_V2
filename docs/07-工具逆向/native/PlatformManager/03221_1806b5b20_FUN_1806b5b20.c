
int FUN_1806b5b20(longlong *param_1,undefined8 *param_2,undefined8 param_3,ulonglong param_4,
                 ulonglong *param_5)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  longlong lStackX_8;
  
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  lStackX_8 = FUN_1805b2d70(param_1 + 2,param_2);
  if ((lStackX_8 == param_1[2]) || (iVar3 = FUN_1805b2b90(param_2,lStackX_8 + 0x20), iVar3 < 0)) {
    lStackX_8 = param_1[2];
  }
  if (lStackX_8 == param_1[2]) {
    lVar5 = (**(code **)(*param_1 + 0x28))();
    if (lVar5 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807ed5d0,&UNK_1807ed7a0,0x103);
      }
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
      iVar3 = -0x1ffffffd;
    }
    else {
      plVar7 = *(longlong **)(lVar5 + 0x28);
      if (plVar7 == (longlong *)0x0) goto code_r0x0001806b5ce3;
      do {
        plVar7 = plVar7 + 1;
code_r0x0001806b5ce3:
        if (*(longlong *)(lVar5 + 0x28) == 0) {
          lVar6 = 0;
        }
        else {
          lVar6 = *(longlong *)(lVar5 + 0x28) + 8;
        }
        if (plVar7 == (longlong *)(lVar6 + (longlong)*(int *)(lVar5 + 0x20) * 8)) {
          if (param_1 != (longlong *)0x0) {
            LeaveCriticalSection(param_1 + 4);
            *(undefined1 *)(param_1 + 9) = 0;
          }
          return -0x1fffffff;
        }
        iVar3 = FUN_1805b2b90(param_2,*(undefined8 *)(*plVar7 + 0x18));
      } while (iVar3 != 0);
      uVar1 = *(ulonglong *)(*(longlong *)(*plVar7 + 0x20) + 0x10);
      *param_5 = uVar1;
      if (param_4 < uVar1) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807e6628,&UNK_1807ed7a0,0x10f,param_4,*param_5);
        }
        if (param_1 != (longlong *)0x0) {
          LeaveCriticalSection(param_1 + 4);
          *(undefined1 *)(param_1 + 9) = 0;
        }
        iVar3 = -0x1fffffee;
      }
      else {
        plVar7 = *(longlong **)(*plVar7 + 0x20);
        if (0xf < (ulonglong)plVar7[3]) {
          plVar7 = (longlong *)*plVar7;
        }
        func_0x000180746604(param_3,plVar7);
        if (param_1 != (longlong *)0x0) {
          LeaveCriticalSection(param_1 + 4);
          *(undefined1 *)(param_1 + 9) = 0;
        }
        iVar3 = 0;
      }
    }
  }
  else {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      puVar8 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar8 = (undefined8 *)*param_2;
      }
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,2,&UNK_1807ed7e8,&UNK_1807ed7a0,0xf5,puVar8);
    }
    *param_5 = *(ulonglong *)(*(longlong *)(lStackX_8 + 0x40) + 0x38);
    iVar3 = FUN_1806aab30(*(undefined8 *)(lStackX_8 + 0x40),param_3,param_4);
    if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807ed7c0,&UNK_1807ed7a0,0xfa,param_2);
    }
    LeaveCriticalSection(param_1 + 4);
    *(undefined1 *)(param_1 + 9) = 0;
  }
  return iVar3;
}

