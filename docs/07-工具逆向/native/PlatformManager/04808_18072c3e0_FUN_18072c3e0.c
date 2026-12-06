
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072c3e0(longlong *param_1,int param_2,undefined1 param_3,byte *param_4)

{
  int *piVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  uint uVar6;
  bool bVar7;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined1 auStack_78 [56];
  ulonglong uStack_40;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar4 = 0;
  uStack_84 = 0;
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      switch((char)param_1[1]) {
      case '\x01':
        func_0x000180718890(param_2,*param_1,param_4);
        break;
      case '\x02':
        func_0x00018072d760(param_2,(int)*param_1,param_4);
        break;
      case '\x03':
        func_0x000180718990(param_2,*param_1,param_4);
        break;
      case '\x04':
        func_0x000180718990(param_2,*param_1,param_4);
        break;
      case '\x05':
        func_0x000180718920(param_2,(int)*param_1,param_4);
        break;
      case '\x06':
        func_0x00018072d800(param_2,*param_1,param_4);
        break;
      case '\a':
        func_0x00018072d7b0(param_2,(int)*param_1,param_4);
        break;
      case '\b':
        func_0x000180718820(param_2,(char)*param_1,param_4);
        break;
      case '\t':
        func_0x0001805718e0(param_2,*param_1,param_4);
        break;
      case '\n':
        FUN_18072d0d0(param_2,*param_1,0);
        break;
      case '\v':
        if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
          FUN_18072d160(param_2,*param_1,param_3);
        }
        else {
          (**(code **)(*(longlong *)*param_1 + 0x80))((longlong *)*param_1,param_2);
        }
        break;
      case '\f':
        func_0x0001806f4540(param_2,*param_1,param_4);
        break;
      case '\r':
        func_0x00018072d8b0(param_2,(int)*param_1,param_4);
        break;
      case '\x0e':
        func_0x000180718920(param_2,(int)*param_1,param_4);
        break;
      case '\x0f':
        func_0x00018072d7b0(param_2,(int)*param_1,param_4);
        break;
      case '\x10':
        func_0x00018072d800(param_2,*param_1,param_4);
        break;
      case '\x11':
        func_0x000180571870(param_2,(int)*param_1,param_4);
        break;
      case '\x12':
        func_0x00018072d850(param_2,*param_1,param_4);
      }
    }
  }
  else if (*(char *)((longlong)param_1 + 0xb) == '\0') {
    switch((char)param_1[1]) {
    case '\x01':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x000180718890(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x02':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x00018072d760(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x03':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x000180718990(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x04':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x000180718990(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x05':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x000180718920(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x06':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x00018072d800(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\a':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x00018072d7b0(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\b':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x000180718820(param_2,*(undefined1 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\t':
      lVar5 = *param_1;
      uVar3 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          param_4 = (byte *)func_0x0001805718e0(param_2,*(undefined8 *)
                                                         (*(longlong *)(lVar5 + 0x10) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = *param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *(int *)(lVar5 + 8));
      }
      break;
    case '\n':
      lVar5 = *param_1;
      uVar3 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          param_4 = (byte *)FUN_18072d0d0(param_2,*(undefined8 *)
                                                   (*(longlong *)(lVar5 + 0x10) + 8 + uVar3),param_3
                                          ,param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = *param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *(int *)(lVar5 + 8));
      }
      break;
    case '\v':
      lVar5 = *param_1;
      uVar3 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          param_4 = (byte *)FUN_18072d160(param_2,*(undefined8 *)
                                                   (*(longlong *)(lVar5 + 0x10) + 8 + uVar3),param_3
                                          ,param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = *param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *(int *)(lVar5 + 8));
      }
      break;
    case '\f':
      lVar5 = *param_1;
      uVar3 = uVar4;
      if (0 < *(int *)(lVar5 + 8)) {
        do {
          param_4 = (byte *)func_0x0001806f4540(param_2,*(undefined8 *)
                                                         (*(longlong *)(lVar5 + 0x10) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = *param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *(int *)(lVar5 + 8));
      }
      break;
    case '\r':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x00018072d8b0(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x0e':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x000180718920(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x0f':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x00018072d7b0(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x10':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x00018072d800(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x11':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x000180571870(param_2,*(undefined4 *)
                                                         (lVar5 + *(longlong *)(piVar1 + 2)),param_4
                                               );
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x12':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x00018072d850(param_2,*(undefined8 *)
                                                         (*(longlong *)(piVar1 + 2) + 8 + uVar3),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
    }
  }
  else if (*(int *)((longlong)param_1 + 0xc) != 0) {
    for (uVar6 = param_2 * 8 | 2; 0x7f < uVar6; uVar6 = uVar6 >> 7) {
      *param_4 = (byte)uVar6 | 0x80;
      param_4 = param_4 + 1;
    }
    *param_4 = (byte)uVar6;
    param_4 = param_4 + 1;
    uVar6 = *(uint *)((longlong)param_1 + 0xc);
    uVar3 = (ulonglong)(int)uVar6;
    if ((int)uVar6 < 0) {
      param_4 = (byte *)func_0x0001806f8d30(uVar3,param_4);
    }
    else {
      while (0x7f < uVar6) {
        *param_4 = (byte)uVar3 | 0x80;
        uVar3 = uVar3 >> 7 & 0x1ffffff;
        param_4 = param_4 + 1;
        uVar6 = (uint)uVar3;
      }
      *param_4 = (byte)uVar3;
      param_4 = param_4 + 1;
    }
    switch((char)param_1[1]) {
    case '\x01':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          *(undefined8 *)param_4 = *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar4);
          param_4 = param_4 + 8;
          uVar6 = (int)uVar3 + 1;
          uVar4 = uVar4 + 8;
          piVar1 = (int *)*param_1;
          uVar3 = (ulonglong)uVar6;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x02':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          *(undefined4 *)param_4 = *(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2));
          param_4 = param_4 + 4;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x03':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x0001806f8d30(*(undefined8 *)
                                                 (*(longlong *)(piVar1 + 2) + 8 + uVar3),param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x04':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          param_4 = (byte *)func_0x0001806f8d30(*(undefined8 *)
                                                 (*(longlong *)(piVar1 + 2) + 8 + uVar3),param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x05':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x0001807188e0(*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x06':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          *(undefined8 *)param_4 = *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar4);
          param_4 = param_4 + 8;
          uVar6 = (int)uVar3 + 1;
          uVar4 = uVar4 + 8;
          piVar1 = (int *)*param_1;
          uVar3 = (ulonglong)uVar6;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\a':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          *(undefined4 *)param_4 = *(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2));
          param_4 = param_4 + 4;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\b':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          bVar7 = *(char *)(*(longlong *)(piVar1 + 2) + 8 + uVar3) != '\0';
          if (0x7fU < bVar7) {
            *param_4 = bVar7 | 0x80;
            param_4 = param_4 + 1;
          }
          *param_4 = 0x7fU >= bVar7 && bVar7;
          param_4 = param_4 + 1;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\t':
    case '\n':
    case '\v':
    case '\f':
      auStack_88[0] = 0;
      uVar2 = func_0x0001806e5510(auStack_78,3,&UNK_180771850,0x1e6);
      uVar2 = FUN_1806e5700(uVar2,&UNK_180771948);
      func_0x0001806e5630(auStack_88,uVar2);
      FUN_1806e55d0(auStack_78);
      break;
    case '\r':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          for (uVar6 = *(uint *)(lVar5 + *(longlong *)(piVar1 + 2)); 0x7f < uVar6;
              uVar6 = uVar6 >> 7) {
            *param_4 = (byte)uVar6 | 0x80;
            param_4 = param_4 + 1;
          }
          *param_4 = (byte)uVar6;
          param_4 = param_4 + 1;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x0e':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          param_4 = (byte *)func_0x0001807188e0(*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)),
                                                param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x0f':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          *(undefined4 *)param_4 = *(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2));
          param_4 = param_4 + 4;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x10':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          *(undefined8 *)param_4 = *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar4);
          param_4 = param_4 + 8;
          uVar6 = (int)uVar3 + 1;
          uVar4 = uVar4 + 8;
          piVar1 = (int *)*param_1;
          uVar3 = (ulonglong)uVar6;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x11':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          for (uVar6 = *(int *)(lVar5 + *(longlong *)(piVar1 + 2)) >> 0x1f ^
                       *(int *)(lVar5 + *(longlong *)(piVar1 + 2)) * 2; 0x7f < uVar6;
              uVar6 = uVar6 >> 7) {
            *param_4 = (byte)uVar6 | 0x80;
            param_4 = param_4 + 1;
          }
          *param_4 = (byte)uVar6;
          param_4 = param_4 + 1;
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          lVar5 = lVar5 + 4;
          piVar1 = (int *)*param_1;
        } while ((int)uVar6 < *piVar1);
      }
      break;
    case '\x12':
      piVar1 = (int *)*param_1;
      uVar3 = uVar4;
      if (0 < *piVar1) {
        do {
          lVar5 = *(longlong *)(*(longlong *)(piVar1 + 2) + 8 + uVar3);
          param_4 = (byte *)func_0x0001806f8d30(lVar5 >> 0x3f ^ lVar5 * 2,param_4);
          uVar6 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar6;
          piVar1 = (int *)*param_1;
          uVar3 = uVar3 + 8;
        } while ((int)uVar6 < *piVar1);
      }
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

