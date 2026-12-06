
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180733270(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  int *piVar1;
  undefined8 uVar2;
  uint uVar3;
  ulonglong uVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [8];
  ulonglong uStack_80;
  undefined8 uStack_78;
  undefined1 auStack_70 [56];
  ulonglong uStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar4 = 0;
  uStack_80 = uStack_80 & 0xffffffff00000000;
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      switch((char)param_1[1]) {
      case '\x01':
        FUN_1806f0090(param_2,*param_1);
        break;
      case '\x02':
        FUN_1806f0280(param_2,(int)*param_1);
        break;
      case '\x03':
        FUN_1806f04d0(param_2,*param_1);
        break;
      case '\x04':
        FUN_1806f04d0(param_2,*param_1);
        break;
      case '\x05':
        FUN_1806f03f0(param_2,(int)*param_1);
        break;
      case '\x06':
        FUN_1806f0200(param_2,*param_1);
        break;
      case '\a':
        FUN_1806f0180(param_2,(int)*param_1);
        break;
      case '\b':
        FUN_1806efc80(param_2,(char)*param_1);
        break;
      case '\t':
        FUN_1806f0930(param_2,*param_1);
        break;
      case '\n':
        FUN_1806f0300(param_2,*param_1);
        break;
      case '\v':
        if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
          FUN_1806f0550(param_2,*param_1);
        }
        else {
          (**(code **)(*(longlong *)*param_1 + 0x70))((longlong *)*param_1,param_2);
        }
        break;
      case '\f':
        FUN_1806efdb0(param_2,*param_1);
        break;
      case '\r':
        FUN_1806f0c70(param_2,(int)*param_1);
        break;
      case '\x0e':
        FUN_1806f03f0(param_2,(int)*param_1);
        break;
      case '\x0f':
        FUN_1806f0180(param_2,(int)*param_1);
        break;
      case '\x10':
        FUN_1806f0200(param_2,*param_1);
        break;
      case '\x11':
        FUN_1806f0760(param_2,(int)*param_1);
        break;
      case '\x12':
        FUN_1806f08a0(param_2,*param_1);
      }
    }
  }
  else if (*(char *)((longlong)param_1 + 0xb) == '\0') {
    switch((char)param_1[1]) {
    case '\x01':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f0090(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x02':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f0280(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x03':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f04d0(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x04':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f04d0(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x05':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f03f0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x06':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f0200(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\a':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f0180(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\b':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806efc80(param_2,*(undefined1 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\t':
      lVar5 = *param_1;
      uVar6 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          FUN_1806f0930(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = *param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *(int *)(lVar5 + 8));
      }
      break;
    case '\n':
      lVar5 = *param_1;
      uVar6 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          FUN_1806f0300(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = *param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *(int *)(lVar5 + 8));
      }
      break;
    case '\v':
      lVar5 = *param_1;
      uVar6 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          FUN_1806f0550(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = *param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *(int *)(lVar5 + 8));
      }
      break;
    case '\f':
      lVar5 = *param_1;
      uVar6 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          FUN_1806efdb0(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = *param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *(int *)(lVar5 + 8));
      }
      break;
    case '\r':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f0c70(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x0e':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f03f0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x0f':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f0180(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x10':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f0200(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x11':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f0760(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x12':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f08a0(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
    }
  }
  else if (*(int *)((longlong)param_1 + 0xc) != 0) {
    func_0x0001806f0c10(param_2,2);
    func_0x0001806f0da0(param_3,*(undefined4 *)((longlong)param_1 + 0xc));
    switch((char)param_1[1]) {
    case '\x01':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          uStack_80 = *(ulonglong *)(*(longlong *)(piVar1 + 2) + 8 + uVar6);
          FUN_1806f8a60(param_3,uStack_80);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x02':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          uStack_80 = CONCAT44(uStack_80._4_4_,*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)));
          FUN_1806f8a10(param_3,*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x03':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f8c70(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x04':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f8c70(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x05':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          func_0x0001806f0110(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x06':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f8a60(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\a':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f8a10(param_3,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\b':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          func_0x0001806efd50(*(undefined1 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\t':
    case '\n':
    case '\v':
    case '\f':
      auStack_88[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_70,3,&UNK_180772010,0x5bd);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180771948);
      func_0x0001806e5630(auStack_88,uVar2);
      FUN_1806e55d0(auStack_70);
      break;
    case '\r':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          func_0x0001806f0d40(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x0e':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          func_0x0001806f0110(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x0f':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_1806f8a10(param_3,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x10':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          FUN_1806f8a60(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x11':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          func_0x0001806f0830(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar3 < *piVar1);
      }
      break;
    case '\x12':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          lVar5 = *(longlong *)(*(longlong *)(piVar1 + 2) + 8 + uVar6);
          FUN_1806f8c70(param_3,lVar5 >> 0x3f ^ lVar5 * 2);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_a8);
  return;
}

