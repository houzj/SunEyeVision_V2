
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1801dd330(uint *param_1,int param_2)

{
  int iVar1;
  uint uVar2;
  undefined8 uVar3;
  int iVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  uint uVar8;
  longlong lVar9;
  ulonglong uVar10;
  int iVar11;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  undefined4 local_84;
  undefined8 local_80;
  undefined1 local_78 [56];
  ulonglong local_40;
  
  local_80 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar7 = 0;
  local_84 = 0;
  uVar5 = 0;
  if (*(char *)((longlong)param_1 + 9) != '\0') {
    iVar11 = 1;
    if (*(char *)((longlong)param_1 + 0xb) == '\0') {
      uVar8 = param_1[2];
      iVar4 = iVar11;
      if (0x7f < (uint)(param_2 * 8)) {
        iVar4 = FUN_1801a6f90();
      }
      if ((char)uVar8 == '\n') {
        iVar4 = iVar4 * 2;
      }
      switch((char)param_1[2]) {
      case '\x01':
      case '\x06':
      case '\x10':
        return (ulonglong)(uint)((iVar4 + 8) * **(int **)param_1);
      case '\x02':
      case '\a':
      case '\x0f':
        return (ulonglong)(uint)((iVar4 + 4) * **(int **)param_1);
      case '\x03':
        goto switchD_1801dd697_caseD_3;
      case '\x04':
        uVar6 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        uVar5 = uVar7;
        if (**(int **)param_1 < 1) {
          return uVar6;
        }
        do {
          iVar11 = FUN_1801a6fd0(*(undefined8 *)
                                  (*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar5));
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar6;
      case '\x05':
        uVar5 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        if (**(int **)param_1 < 1) {
          return uVar5;
        }
        lVar9 = 8;
        do {
          uVar8 = *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar4 = 10;
          if ((-1 < (int)uVar8) && (iVar4 = iVar11, 0x7f < uVar8)) {
            iVar4 = FUN_1801a6f90();
          }
          uVar5 = (ulonglong)(uint)((int)uVar5 + iVar4);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar5;
      case '\b':
        return (ulonglong)(uint)((iVar4 + 1) * **(int **)param_1);
      case '\t':
        uVar6 = (ulonglong)(uint)(*(int *)(*(longlong *)param_1 + 8) * iVar4);
        uVar5 = uVar7;
        if (*(int *)(*(longlong *)param_1 + 8) < 1) {
          return uVar6;
        }
        do {
          iVar11 = FUN_180001e70(*(undefined8 *)
                                  (*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar5));
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < *(int *)(*(longlong *)param_1 + 8));
        return uVar6;
      case '\n':
        uVar6 = (ulonglong)(uint)(*(int *)(*(longlong *)param_1 + 8) * iVar4);
        uVar5 = uVar7;
        if (*(int *)(*(longlong *)param_1 + 8) < 1) {
          return uVar6;
        }
        do {
          iVar11 = (**(code **)(**(longlong **)
                                  (*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar5) + 0x58))
                             ();
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < *(int *)(*(longlong *)param_1 + 8));
        return uVar6;
      case '\v':
        uVar6 = (ulonglong)(uint)(*(int *)(*(longlong *)param_1 + 8) * iVar4);
        uVar5 = uVar7;
        if (*(int *)(*(longlong *)param_1 + 8) < 1) {
          return uVar6;
        }
        do {
          iVar11 = FUN_1801a0180(*(undefined8 *)
                                  (*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar5));
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < *(int *)(*(longlong *)param_1 + 8));
        return uVar6;
      case '\f':
        uVar6 = (ulonglong)(uint)(*(int *)(*(longlong *)param_1 + 8) * iVar4);
        uVar5 = uVar7;
        if (*(int *)(*(longlong *)param_1 + 8) < 1) {
          return uVar6;
        }
        do {
          iVar11 = FUN_180001e70(*(undefined8 *)
                                  (*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar5));
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < *(int *)(*(longlong *)param_1 + 8));
        return uVar6;
      case '\r':
        uVar5 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        if (**(int **)param_1 < 1) {
          return uVar5;
        }
        lVar9 = 8;
        do {
          iVar4 = iVar11;
          if (0x7f < *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8))) {
            iVar4 = FUN_1801a6f90();
          }
          uVar5 = (ulonglong)(uint)((int)uVar5 + iVar4);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar5;
      case '\x0e':
        uVar5 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        if (**(int **)param_1 < 1) {
          return uVar5;
        }
        lVar9 = 8;
        do {
          uVar8 = *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar4 = 10;
          if ((-1 < (int)uVar8) && (iVar4 = iVar11, 0x7f < uVar8)) {
            iVar4 = FUN_1801a6f90();
          }
          uVar5 = (ulonglong)(uint)((int)uVar5 + iVar4);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar5;
      case '\x11':
        uVar5 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        if (**(int **)param_1 < 1) {
          return uVar5;
        }
        lVar9 = 8;
        do {
          iVar4 = *(int *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar1 = iVar11;
          if (0x7f < (uint)(iVar4 >> 0x1f ^ iVar4 * 2)) {
            iVar1 = FUN_1801a6f90();
          }
          uVar5 = (ulonglong)(uint)((int)uVar5 + iVar1);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar5;
      case '\x12':
        uVar6 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
        uVar5 = uVar7;
        if (**(int **)param_1 < 1) {
          return uVar6;
        }
        do {
          lVar9 = *(longlong *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar5);
          iVar11 = FUN_1801a6fd0(lVar9 >> 0x3f ^ lVar9 * 2);
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          uVar5 = uVar5 + 8;
        } while ((int)uVar8 < **(int **)param_1);
        return uVar6;
      default:
        return 0;
      }
    }
    uVar6 = uVar7;
    switch((char)param_1[2]) {
    case '\x01':
    case '\x06':
    case '\x10':
      uVar6 = (ulonglong)(uint)(**(int **)param_1 << 3);
      break;
    case '\x02':
    case '\a':
    case '\x0f':
      uVar6 = (ulonglong)(uint)(**(int **)param_1 << 2);
      break;
    case '\x03':
      uVar6 = uVar5;
      uVar5 = uVar7;
      uVar10 = uVar7;
      if (0 < **(int **)param_1) {
        do {
          iVar4 = FUN_1801a6fd0(*(undefined8 *)
                                 (*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar10));
          uVar6 = (ulonglong)(uint)((int)uVar7 + iVar4);
          uVar8 = (int)uVar5 + 1;
          uVar7 = uVar6;
          uVar5 = (ulonglong)uVar8;
          uVar10 = uVar10 + 8;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\x04':
      uVar6 = uVar5;
      uVar5 = uVar7;
      uVar10 = uVar7;
      if (0 < **(int **)param_1) {
        do {
          iVar4 = FUN_1801a6fd0(*(undefined8 *)
                                 (*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar10));
          uVar6 = (ulonglong)(uint)((int)uVar7 + iVar4);
          uVar8 = (int)uVar5 + 1;
          uVar7 = uVar6;
          uVar5 = (ulonglong)uVar8;
          uVar10 = uVar10 + 8;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\x05':
      uVar6 = uVar5;
      if (0 < **(int **)param_1) {
        lVar9 = 8;
        uVar6 = uVar7;
        do {
          uVar8 = *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar4 = 10;
          if ((-1 < (int)uVar8) && (iVar4 = iVar11, 0x7f < uVar8)) {
            iVar4 = FUN_1801a6f90();
          }
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar4);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\b':
      uVar6 = (ulonglong)**(uint **)param_1;
      break;
    case '\t':
    case '\n':
    case '\v':
    case '\f':
      local_88[0] = 0;
      uVar3 = FUN_180193b80(local_78,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc"
                            ,0x62d);
      uVar3 = FUN_180193d70(uVar3,"Non-primitive types can\'t be packed.");
      FUN_180193ca0(local_88,uVar3);
      FUN_180193c40(local_78);
      uVar6 = uVar5;
      break;
    case '\r':
      uVar6 = uVar5;
      if (0 < **(int **)param_1) {
        lVar9 = 8;
        uVar6 = uVar7;
        do {
          iVar4 = iVar11;
          if (0x7f < *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8))) {
            iVar4 = FUN_1801a6f90();
          }
          uVar6 = (ulonglong)(uint)((int)uVar6 + iVar4);
          uVar8 = (int)uVar7 + 1;
          uVar7 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\x0e':
      uVar6 = uVar5;
      if (0 < **(int **)param_1) {
        lVar9 = 8;
        uVar5 = uVar7;
        do {
          uVar8 = *(uint *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar4 = 10;
          if ((-1 < (int)uVar8) && (iVar4 = iVar11, 0x7f < uVar8)) {
            iVar4 = FUN_1801a6f90();
          }
          uVar7 = (ulonglong)(uint)((int)uVar7 + iVar4);
          uVar8 = (int)uVar5 + 1;
          uVar5 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
          uVar6 = uVar7;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\x11':
      uVar6 = uVar5;
      if (0 < **(int **)param_1) {
        lVar9 = 8;
        uVar5 = uVar7;
        do {
          iVar4 = *(int *)(lVar9 + *(longlong *)(*(longlong *)param_1 + 8));
          iVar1 = iVar11;
          if (0x7f < (uint)(iVar4 >> 0x1f ^ iVar4 * 2)) {
            iVar1 = FUN_1801a6f90();
          }
          uVar7 = (ulonglong)(uint)((int)uVar7 + iVar1);
          uVar8 = (int)uVar5 + 1;
          uVar5 = (ulonglong)uVar8;
          lVar9 = lVar9 + 4;
          uVar6 = uVar7;
        } while ((int)uVar8 < **(int **)param_1);
      }
      break;
    case '\x12':
      uVar6 = uVar5;
      uVar5 = uVar7;
      uVar10 = uVar7;
      if (0 < **(int **)param_1) {
        do {
          lVar9 = *(longlong *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar10);
          iVar4 = FUN_1801a6fd0(lVar9 >> 0x3f ^ lVar9 * 2);
          uVar7 = (ulonglong)(uint)((int)uVar7 + iVar4);
          uVar8 = (int)uVar5 + 1;
          uVar6 = uVar7;
          uVar5 = (ulonglong)uVar8;
          uVar10 = uVar10 + 8;
        } while ((int)uVar8 < **(int **)param_1);
      }
    }
    uVar8 = (uint)uVar6;
    param_1[3] = uVar8;
    if ((int)uVar8 < 1) {
      return uVar6;
    }
    iVar4 = iVar11;
    if (0x7f < uVar8) {
      iVar4 = FUN_1801a6f90(uVar6);
    }
    iVar4 = uVar8 + iVar4;
    if (0x7f < (param_2 * 8 | 2U)) {
      iVar11 = FUN_1801a6f90();
      return (ulonglong)(uint)(iVar4 + iVar11);
    }
    goto LAB_1801dda97;
  }
  if ((*(byte *)((longlong)param_1 + 10) & 0xf) != 0) {
    return 0;
  }
  uVar8 = param_1[2];
  iVar11 = 1;
  if ((uint)(param_2 * 8) < 0x80) {
    uVar7 = 1;
  }
  else {
    uVar2 = FUN_1801a6f90();
    uVar7 = (ulonglong)uVar2;
  }
  if ((char)uVar8 == '\n') {
    uVar7 = (ulonglong)(uint)((int)uVar7 * 2);
  }
  iVar4 = (int)uVar7;
  switch((char)param_1[2]) {
  case '\x01':
  case '\x06':
  case '\x10':
    uVar7 = (ulonglong)(iVar4 + 8);
    break;
  case '\x02':
  case '\a':
  case '\x0f':
    uVar7 = (ulonglong)(iVar4 + 4);
    break;
  case '\x03':
  case '\x04':
    iVar11 = FUN_1801a6fd0(*(undefined8 *)param_1);
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\x05':
  case '\x0e':
    if ((int)*param_1 < 0) {
      iVar11 = 10;
    }
    else if (*param_1 < 0x80) {
      iVar11 = 1;
    }
    else {
      iVar11 = FUN_1801a6f90();
    }
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\b':
    uVar7 = (ulonglong)(iVar4 + 1);
    break;
  case '\t':
    iVar11 = FUN_180001e70(*(undefined8 *)param_1);
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\n':
    iVar11 = (**(code **)(**(longlong **)param_1 + 0x58))();
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\v':
    if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
      iVar11 = FUN_1801a0180();
      uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    }
    else {
      uVar8 = (**(code **)(**(longlong **)param_1 + 0x48))();
      if (0x7f < uVar8) {
        iVar11 = FUN_1801a6f90(uVar8);
      }
      uVar7 = (ulonglong)(iVar4 + iVar11 + uVar8);
    }
    break;
  case '\f':
    iVar11 = FUN_180001e70(*(undefined8 *)param_1);
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\r':
    if (0x7f < *param_1) {
      iVar11 = FUN_1801a6f90();
    }
    goto LAB_1801dda97;
  case '\x11':
    if (0x7f < ((int)*param_1 >> 0x1f ^ *param_1 * 2)) {
      iVar11 = FUN_1801a6f90();
      return (ulonglong)(uint)(iVar4 + iVar11);
    }
LAB_1801dda97:
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
    break;
  case '\x12':
    iVar11 = FUN_1801a6fd0(*(longlong *)param_1 >> 0x3f ^ *(longlong *)param_1 * 2);
    uVar7 = (ulonglong)(uint)(iVar4 + iVar11);
  }
  return uVar7;
switchD_1801dd697_caseD_3:
  uVar6 = (ulonglong)(uint)(**(int **)param_1 * iVar4);
  uVar5 = uVar7;
  if (**(int **)param_1 < 1) {
    return uVar6;
  }
  do {
    iVar11 = FUN_1801a6fd0(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar5));
    uVar6 = (ulonglong)(uint)((int)uVar6 + iVar11);
    uVar8 = (int)uVar7 + 1;
    uVar7 = (ulonglong)uVar8;
    uVar5 = uVar5 + 8;
  } while ((int)uVar8 < **(int **)param_1);
  return uVar6;
}

