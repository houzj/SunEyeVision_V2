
void FUN_1806ad6c0(longlong param_1,longlong param_2,undefined8 param_3,longlong *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  if (param_2 != 0) {
    fprintf(param_2,&UNK_1807eca20);
  }
  if (param_4 != (longlong *)0x0) {
    uVar1 = ((longlong *)*param_4)[1];
    uVar2 = *(longlong *)*param_4 + 6;
    if (uVar1 < uVar2) {
      FUN_1806ab9e0(param_4,uVar1 + uVar2);
    }
    memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca20,6);
    *(ulonglong *)*param_4 = uVar2;
    *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
  }
  if (**(longlong **)(param_1 + 0x50) != 0) {
    if (param_2 != 0) {
      fprintf(param_2,&UNK_1807eca98,*(longlong **)(param_1 + 0x50) + 2);
    }
    if (param_4 != (longlong *)0x0) {
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 9;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807ecaa8,9);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
      FUN_1806abb70(param_4,*(undefined8 **)(param_1 + 0x50) + 2,**(undefined8 **)(param_1 + 0x50));
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 2;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca84,2);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
    }
  }
  if (**(longlong **)(param_1 + 0x58) != 0) {
    if (param_2 != 0) {
      fprintf(param_2,&UNK_1807eca88,*(longlong **)(param_1 + 0x58) + 2);
    }
    if (param_4 != (longlong *)0x0) {
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 10;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca60,10);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
      FUN_1806abb70(param_4,*(undefined8 **)(param_1 + 0x58) + 2,**(undefined8 **)(param_1 + 0x58));
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 2;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca84,2);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
    }
  }
  if (**(longlong **)(param_1 + 0x60) != 0) {
    if (param_2 != 0) {
      fprintf(param_2,&UNK_1807eca70,*(longlong **)(param_1 + 0x60) + 2);
    }
    if (param_4 != (longlong *)0x0) {
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 0xc;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca48,0xc);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
      FUN_1806abb70(param_4,*(undefined8 **)(param_1 + 0x60) + 2,**(undefined8 **)(param_1 + 0x60));
      uVar1 = ((longlong *)*param_4)[1];
      uVar2 = *(longlong *)*param_4 + 2;
      if (uVar1 < uVar2) {
        FUN_1806ab9e0(param_4,uVar1 + uVar2);
      }
      memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca84,2);
      *(ulonglong *)*param_4 = uVar2;
      *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
    }
  }
  if (param_2 != 0) {
    fprintf(param_2,&UNK_1807eca58);
  }
  if (param_4 != (longlong *)0x0) {
    uVar1 = ((longlong *)*param_4)[1];
    uVar2 = *(longlong *)*param_4 + 2;
    if (uVar1 < uVar2) {
      FUN_1806ab9e0(param_4,uVar1 + uVar2);
    }
    memmove(*param_4 + *(longlong *)*param_4 + 0x10,&UNK_1807eca58,2);
    *(ulonglong *)*param_4 = uVar2;
    *(undefined1 *)(*param_4 + 0x10 + uVar2) = 0;
  }
  return;
}

