
int FUN_180153264(undefined8 param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  undefined4 uVar3;
  uint uVar4;
  int *piVar5;
  int *piVar6;
  ulonglong uVar7;
  int *piVar8;
  int aiStack_28 [4];
  
  piVar5 = (int *)0x0;
  if (param_3 == (int *)0x0) {
    piVar6 = aiStack_28;
    uVar7 = CreateEventA(0,0,0,0);
    piVar8 = piVar5;
    if (uVar7 != 0) goto code_r0x0001801532a4;
code_r0x00018015333d:
    iVar1 = -1;
  }
  else {
    uVar7 = *(ulonglong *)(param_3 + 6);
    piVar6 = param_3;
    piVar8 = param_3;
    if ((uVar7 & 1) != 0) {
      uVar7 = uVar7 & 0xfffffffffffffffe;
      piVar8 = piVar5;
    }
code_r0x0001801532a4:
    *piVar6 = 0x103;
    iVar1 = FUN_180152d28(param_1,uVar7,0,piVar8,piVar6,0x12024,param_2,0x20,param_2,0x20);
    if (param_3 == (int *)0x0) {
      if ((iVar1 == 0x103) &&
         (iVar2 = WaitForSingleObject(uVar7,0xffffffff), iVar1 = aiStack_28[0], iVar2 == -1)) {
        uVar3 = GetLastError();
        CloseHandle(uVar7);
        WSASetLastError(uVar3);
        goto code_r0x00018015333d;
      }
      CloseHandle(uVar7);
    }
    if (iVar1 != 0) {
      if (iVar1 == 0x103) {
        piVar5 = (int *)0x3e5;
      }
      else {
        uVar4 = func_0x000180152f74(iVar1);
        piVar5 = (int *)(ulonglong)uVar4;
      }
    }
    WSASetLastError(piVar5);
    iVar1 = -(uint)((int)piVar5 != 0);
  }
  return iVar1;
}

