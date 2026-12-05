
void FUN_18063eb30(longlong param_1,longlong *param_2,undefined4 *param_3,undefined8 *param_4)

{
  char *pcVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar4 = 0;
  lVar2 = param_2[3] + SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(param_2[3]),8);
  lVar2 = (lVar2 >> 0x17) - (lVar2 >> 0x3f);
  if ((*(longlong *)(param_1 + 0x18) != lVar2) || (*(longlong *)(param_1 + 0x30) == 0)) {
    *(undefined8 *)(param_1 + 0x30) = 0;
    if (*(longlong *)(param_1 + 0x38) == 0) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x5b;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646770(param_3[5] + 0x76c,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646830(param_3[4] + 1,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646830(param_3[3],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x20;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646830(param_3[2],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646830(param_3[1],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180646830(*param_3,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2e;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    *(longlong *)(param_1 + 0x18) = lVar2;
  }
  lVar2 = *(longlong *)(param_1 + 0x28);
  lVar5 = *(longlong *)(param_1 + 0x30) + lVar2;
  uVar3 = (param_4[2] - lVar2) + lVar5;
  if ((ulonglong)param_4[3] < uVar3) {
    (**(code **)*param_4)(param_4,uVar3);
  }
  memmove(param_4[2] + param_4[1],lVar2,lVar5 - lVar2);
  param_4[2] = uVar3;
  lVar2 = param_2[3];
  lVar5 = SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(lVar2),8) + lVar2;
  FUN_1806469e0((int)(lVar2 / 10000) + ((int)(lVar5 >> 0x17) - (int)(lVar5 >> 0x3f)) * -1000,param_4
               );
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
  param_4[2] = param_4[2] + 1;
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  lVar2 = param_4[2];
  if (param_2[1] != 0) {
    if ((ulonglong)param_4[3] < lVar2 + 1U) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
    param_4[2] = param_4[2] + 1;
    lVar2 = *param_2;
    if (lVar2 != 0) {
      FUN_180647f00(param_4,lVar2,param_2[1] + lVar2);
    }
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
    param_4[2] = param_4[2] + 1;
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
    param_4[2] = param_4[2] + 1;
    lVar2 = param_4[2];
  }
  if ((ulonglong)param_4[3] < lVar2 + 1U) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
  param_4[2] = param_4[2] + 1;
  param_2[5] = param_4[2];
  lVar2 = (longlong)(int)param_2[2] * 0x10;
  lVar5 = *(longlong *)(lVar2 + 0x180857c40);
  if (lVar5 != 0) {
    FUN_180647f00(param_4,lVar5,*(longlong *)(lVar2 + 0x180857c48) + lVar5);
  }
  param_2[6] = param_4[2];
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
  param_4[2] = param_4[2] + 1;
  if ((ulonglong)param_4[3] < param_4[2] + 1) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
  param_4[2] = param_4[2] + 1;
  if ((int)param_2[8] != 0) {
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
    param_4[2] = param_4[2] + 1;
    pcVar1 = (char *)param_2[7];
    if (*pcVar1 != '\0') {
      lVar4 = -1;
      do {
        lVar4 = lVar4 + 1;
      } while (pcVar1[lVar4] != '\0');
    }
    FUN_180647f00(param_4,pcVar1,pcVar1 + lVar4);
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
    param_4[2] = param_4[2] + 1;
    FUN_180646770((int)param_2[8],param_4);
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5d;
    param_4[2] = param_4[2] + 1;
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x20;
    param_4[2] = param_4[2] + 1;
  }
  lVar2 = param_2[10];
  if (lVar2 != 0) {
    FUN_180647f00(param_4,lVar2,param_2[0xb] + lVar2);
  }
  return;
}

