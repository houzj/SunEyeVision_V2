
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined1 * FUN_18063af80(double param_1,undefined2 *param_2,int param_3)

{
  undefined1 *puVar1;
  longlong lVar2;
  int iVar3;
  undefined2 *puVar4;
  longlong lVar5;
  int iVar6;
  uint uVar7;
  uint uVar8;
  int in_stack_00000020;
  
  uVar7 = SUB84(param_1,0);
  if (ABS(param_1) == 0.0) {
    if (((ulonglong)param_1 & 0x8000000000000000) != 0) {
      *(undefined1 *)param_2 = 0x2d;
      param_2 = (undefined2 *)((longlong)param_2 + 1);
    }
    *param_2 = 0x2e30;
    *(undefined1 *)(param_2 + 1) = 0x30;
    return (undefined1 *)((longlong)param_2 + 3);
  }
  uVar8 = uVar7;
  if (param_1 < 0.0) {
    uVar8 = uVar7 ^ _UNK_1807ee890;
    *(undefined1 *)param_2 = 0x2d;
    param_2 = (undefined2 *)((longlong)param_2 + 1);
  }
  FUN_18063ab00(uVar8,param_2,&stack0x00000020,&stack0x00000008);
  lVar5 = (longlong)in_stack_00000020;
  iVar3 = in_stack_00000020 + uVar7;
  if (((int)uVar7 < 0) || (0x15 < iVar3)) {
    if (iVar3 - 1U < 0x15) {
      memmove((undefined1 *)((longlong)param_2 + (longlong)(iVar3 + 1)),
              (undefined1 *)((longlong)iVar3 + (longlong)param_2),
              (longlong)(in_stack_00000020 - iVar3));
      *(undefined1 *)((longlong)iVar3 + (longlong)param_2) = 0x2e;
      if ((int)(uVar7 + param_3) < 0) {
        param_3 = iVar3 + param_3;
        for (lVar5 = (longlong)param_3; iVar3 + 1 < lVar5; lVar5 = lVar5 + -1) {
          if (*(char *)(lVar5 + (longlong)param_2) != '0') {
code_r0x00018063aef7:
            return (undefined1 *)((longlong)(param_3 + 1) + (longlong)param_2);
          }
          param_3 = param_3 + -1;
        }
        puVar1 = (undefined1 *)((longlong)(iVar3 + 2) + (longlong)param_2);
      }
      else {
        puVar1 = (undefined1 *)((longlong)(in_stack_00000020 + 1) + (longlong)param_2);
      }
    }
    else if (iVar3 + 5U < 6) {
      iVar6 = -iVar3 + 2;
      memmove((undefined1 *)((longlong)iVar6 + (longlong)param_2),param_2,lVar5);
      *param_2 = 0x2e30;
      if (2 < iVar6) {
        puVar4 = param_2 + 1;
        for (lVar5 = (longlong)-iVar3; lVar5 != 0; lVar5 = lVar5 + -1) {
          *(undefined1 *)puVar4 = 0x30;
          puVar4 = (undefined2 *)((longlong)puVar4 + 1);
        }
      }
      if (param_3 < in_stack_00000020 - iVar3) {
        param_3 = param_3 + 1;
        for (lVar5 = (longlong)param_3; 2 < lVar5; lVar5 = lVar5 + -1) {
          if (*(char *)(lVar5 + (longlong)param_2) != '0') goto code_r0x00018063aef7;
          param_3 = param_3 + -1;
        }
        puVar1 = (undefined1 *)((longlong)param_2 + 3);
      }
      else {
        puVar1 = (undefined1 *)((longlong)(iVar6 + in_stack_00000020) + (longlong)param_2);
      }
    }
    else if (iVar3 < -param_3) {
      *param_2 = 0x2e30;
      *(undefined1 *)(param_2 + 1) = 0x30;
      puVar1 = (undefined1 *)((longlong)param_2 + 3);
    }
    else {
      if (in_stack_00000020 == 1) {
        *(undefined1 *)((longlong)param_2 + 1) = 0x65;
        param_2 = param_2 + 1;
      }
      else {
        memmove(param_2 + 1,(undefined1 *)((longlong)param_2 + 1),(longlong)(in_stack_00000020 + -1)
               );
        *(undefined1 *)((longlong)param_2 + 1) = 0x2e;
        *(undefined1 *)(lVar5 + 1 + (longlong)param_2) = 0x65;
        param_2 = (undefined2 *)((longlong)(in_stack_00000020 + 2) + (longlong)param_2);
      }
      puVar1 = (undefined1 *)func_0x00018063ad20(iVar3 - 1U,param_2);
    }
  }
  else {
    if (in_stack_00000020 < iVar3) {
      puVar1 = (undefined1 *)((longlong)param_2 + lVar5);
      for (lVar2 = (longlong)(iVar3 - in_stack_00000020); lVar2 != 0; lVar2 = lVar2 + -1) {
        *puVar1 = 0x30;
        puVar1 = puVar1 + 1;
      }
    }
    *(undefined2 *)((longlong)iVar3 + (longlong)param_2) = 0x302e;
    puVar1 = (undefined1 *)((longlong)(iVar3 + 2) + (longlong)param_2);
  }
  return puVar1;
}

