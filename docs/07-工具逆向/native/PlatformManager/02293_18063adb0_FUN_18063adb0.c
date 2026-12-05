
longlong FUN_18063adb0(undefined2 *param_1,int param_2,int param_3,int param_4)

{
  longlong lVar1;
  int iVar2;
  undefined1 *puVar3;
  undefined2 *puVar4;
  longlong lVar5;
  int iVar6;
  
  lVar5 = (longlong)param_2;
  iVar2 = param_2 + param_3;
  if ((param_3 < 0) || (0x15 < iVar2)) {
    if (iVar2 - 1U < 0x15) {
      memmove((longlong)param_1 + (longlong)(iVar2 + 1),
              (undefined1 *)((longlong)iVar2 + (longlong)param_1),(longlong)(param_2 - iVar2));
      *(undefined1 *)((longlong)iVar2 + (longlong)param_1) = 0x2e;
      if (param_3 + param_4 < 0) {
        param_4 = iVar2 + param_4;
        for (lVar5 = (longlong)param_4; iVar2 + 1 < lVar5; lVar5 = lVar5 + -1) {
          if (*(char *)(lVar5 + (longlong)param_1) != '0') {
code_r0x00018063aef7:
            return (longlong)(param_4 + 1) + (longlong)param_1;
          }
          param_4 = param_4 + -1;
        }
        lVar5 = (longlong)(iVar2 + 2) + (longlong)param_1;
      }
      else {
        lVar5 = (longlong)(param_2 + 1) + (longlong)param_1;
      }
    }
    else if (iVar2 + 5U < 6) {
      iVar6 = -iVar2 + 2;
      memmove((longlong)iVar6 + (longlong)param_1,param_1,lVar5);
      *param_1 = 0x2e30;
      if (2 < iVar6) {
        puVar4 = param_1 + 1;
        for (lVar5 = (longlong)-iVar2; lVar5 != 0; lVar5 = lVar5 + -1) {
          *(undefined1 *)puVar4 = 0x30;
          puVar4 = (undefined2 *)((longlong)puVar4 + 1);
        }
      }
      if (param_4 < param_2 - iVar2) {
        param_4 = param_4 + 1;
        for (lVar5 = (longlong)param_4; 2 < lVar5; lVar5 = lVar5 + -1) {
          if (*(char *)(lVar5 + (longlong)param_1) != '0') goto code_r0x00018063aef7;
          param_4 = param_4 + -1;
        }
        lVar5 = (longlong)param_1 + 3;
      }
      else {
        lVar5 = (longlong)(iVar6 + param_2) + (longlong)param_1;
      }
    }
    else if (iVar2 < -param_4) {
      *param_1 = 0x2e30;
      *(undefined1 *)(param_1 + 1) = 0x30;
      lVar5 = (longlong)param_1 + 3;
    }
    else {
      if (param_2 == 1) {
        *(undefined1 *)((longlong)param_1 + 1) = 0x65;
        param_1 = param_1 + 1;
      }
      else {
        memmove(param_1 + 1,(longlong)param_1 + 1,(longlong)(param_2 + -1));
        *(undefined1 *)((longlong)param_1 + 1) = 0x2e;
        *(undefined1 *)(lVar5 + 1 + (longlong)param_1) = 0x65;
        param_1 = (undefined2 *)((longlong)(param_2 + 2) + (longlong)param_1);
      }
      lVar5 = func_0x00018063ad20(iVar2 - 1U,param_1);
    }
  }
  else {
    if (param_2 < iVar2) {
      puVar3 = (undefined1 *)((longlong)param_1 + lVar5);
      for (lVar1 = (longlong)(iVar2 - param_2); lVar1 != 0; lVar1 = lVar1 + -1) {
        *puVar3 = 0x30;
        puVar3 = puVar3 + 1;
      }
    }
    *(undefined2 *)((longlong)iVar2 + (longlong)param_1) = 0x302e;
    lVar5 = (longlong)(iVar2 + 2) + (longlong)param_1;
  }
  return lVar5;
}

