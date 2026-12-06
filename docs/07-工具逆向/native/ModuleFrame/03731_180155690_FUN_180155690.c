
void FUN_180155690(longlong param_1,longlong *param_2,undefined4 *param_3,undefined8 *param_4)

{
  void *_Src;
  size_t _Size;
  char *pcVar1;
  undefined *puVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong lVar6;
  
  lVar6 = 0;
  lVar4 = param_2[3] + SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(param_2[3]),8);
  lVar4 = (lVar4 >> 0x17) - (lVar4 >> 0x3f);
  if ((*(longlong *)(param_1 + 0x18) != lVar4) || (*(longlong *)(param_1 + 0x30) == 0)) {
    *(undefined8 *)(param_1 + 0x30) = 0;
    if (*(longlong *)(param_1 + 0x38) == 0) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x5b;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_180155420(param_3[5] + 0x76c,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_1801554e0(param_3[4] + 1,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2d;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_1801554e0(param_3[3],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x20;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_1801554e0(param_3[2],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_1801554e0(param_3[1],param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x3a;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    FUN_1801554e0(*param_3,param_1 + 0x20);
    if (*(ulonglong *)(param_1 + 0x38) < *(longlong *)(param_1 + 0x30) + 1U) {
      (*(code *)**(undefined8 **)(param_1 + 0x20))(param_1 + 0x20);
    }
    *(undefined1 *)(*(longlong *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x30)) = 0x2e;
    *(longlong *)(param_1 + 0x30) = *(longlong *)(param_1 + 0x30) + 1;
    *(longlong *)(param_1 + 0x18) = lVar4;
  }
  _Src = *(void **)(param_1 + 0x28);
  _Size = *(size_t *)(param_1 + 0x30);
  uVar5 = (longlong)_Src + (param_4[2] - (longlong)_Src) + _Size;
  if ((ulonglong)param_4[3] < uVar5) {
    (**(code **)*param_4)(param_4,uVar5);
  }
  memmove((void *)(param_4[2] + param_4[1]),_Src,_Size);
  param_4[2] = uVar5;
  lVar4 = param_2[3];
  lVar3 = SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(lVar4),8) + lVar4;
  FUN_180157020((int)(lVar4 / 10000) + ((int)(lVar3 >> 0x17) - (int)(lVar3 >> 0x3f)) * -1000,param_4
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
  lVar4 = param_4[2];
  if (param_2[1] != 0) {
    if ((ulonglong)param_4[3] < lVar4 + 1U) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
    param_4[2] = param_4[2] + 1;
    lVar4 = *param_2;
    if (lVar4 != 0) {
      FUN_180159fb0(param_4,lVar4,param_2[1] + lVar4);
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
    lVar4 = param_4[2];
  }
  if ((ulonglong)param_4[3] < lVar4 + 1U) {
    (**(code **)*param_4)(param_4);
  }
  *(undefined1 *)(param_4[2] + param_4[1]) = 0x5b;
  param_4[2] = param_4[2] + 1;
  param_2[5] = param_4[2];
  puVar2 = (&PTR_s_trace_1802a6610)[(longlong)(int)param_2[2] * 2];
  if (puVar2 != (undefined *)0x0) {
    FUN_180159fb0(param_4,puVar2,
                  puVar2 + *(longlong *)(&DAT_1802a6618 + (longlong)(int)param_2[2] * 0x10));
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
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (pcVar1[lVar6] != '\0');
    }
    FUN_180159fb0(param_4,pcVar1,pcVar1 + lVar6);
    if ((ulonglong)param_4[3] < param_4[2] + 1) {
      (**(code **)*param_4)(param_4);
    }
    *(undefined1 *)(param_4[2] + param_4[1]) = 0x3a;
    param_4[2] = param_4[2] + 1;
    FUN_180155420((int)param_2[8],param_4);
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
  lVar4 = param_2[10];
  if (lVar4 != 0) {
    FUN_180159fb0(param_4,lVar4,param_2[0xb] + lVar4);
  }
  return;
}

