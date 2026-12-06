
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801e1010(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  int *piVar1;
  undefined8 uVar2;
  uint uVar3;
  ulonglong uVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [8];
  ulonglong local_80;
  undefined8 local_78;
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_78 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  uVar4 = 0;
  local_80 = local_80 & 0xffffffff00000000;
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      switch((char)param_1[1]) {
      case '\x01':
        FUN_18019e870(param_2,*param_1);
        break;
      case '\x02':
        FUN_18019ea50(param_2,(int)*param_1);
        break;
      case '\x03':
        FUN_18019f500(param_2,*param_1);
        break;
      case '\x04':
        FUN_18019f500(param_2,*param_1);
        break;
      case '\x05':
        FUN_18019e8f0(param_2,(int)*param_1);
        break;
      case '\x06':
        FUN_18019ee40(param_2,*param_1);
        break;
      case '\a':
        FUN_18019e9d0(param_2,(int)*param_1);
        break;
      case '\b':
        FUN_18019e460(param_2,(char)*param_1);
        break;
      case '\t':
        FUN_18019f090(param_2,*param_1);
        break;
      case '\n':
        FUN_18019ead0(param_2,*param_1);
        break;
      case '\v':
        if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
          FUN_18019ec30(param_2,*param_1);
        }
        else {
          (**(code **)(*(longlong *)*param_1 + 0x70))((longlong *)*param_1,param_2);
        }
        break;
      case '\f':
        FUN_18019e590(param_2,*param_1);
        break;
      case '\r':
        FUN_18019f3d0(param_2,(int)*param_1);
        break;
      case '\x0e':
        FUN_18019e8f0(param_2,(int)*param_1);
        break;
      case '\x0f':
        FUN_18019e9d0(param_2,(int)*param_1);
        break;
      case '\x10':
        FUN_18019ee40(param_2,*param_1);
        break;
      case '\x11':
        FUN_18019eec0(param_2,(int)*param_1);
        break;
      case '\x12':
        FUN_18019f000(param_2,*param_1);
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
          FUN_18019e870(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019ea50(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019f500(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019f500(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019e8f0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019ee40(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019e9d0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019e460(param_2,*(undefined1 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019f090(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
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
          FUN_18019ead0(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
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
          FUN_18019ec30(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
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
          FUN_18019e590(param_2,*(undefined8 *)(*(longlong *)(lVar5 + 0x10) + 8 + uVar6),param_3);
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
          FUN_18019f3d0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019e8f0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019e9d0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019ee40(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
          FUN_18019eec0(param_2,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019f000(param_2,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
    }
  }
  else if (*(int *)((longlong)param_1 + 0xc) != 0) {
    FUN_18019f370(param_2,2);
    FUN_18019f580(param_3,*(undefined4 *)((longlong)param_1 + 0xc));
    switch((char)param_1[1]) {
    case '\x01':
      piVar1 = (int *)*param_1;
      uVar6 = uVar4;
      if (0 < *piVar1) {
        do {
          local_80 = *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6);
          FUN_1801a7140(param_3,local_80);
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
          local_80 = CONCAT44(local_80._4_4_,*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)));
          FUN_1801a70f0(param_3,*(undefined4 *)(lVar5 + *(longlong *)(piVar1 + 2)));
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
          FUN_1801a7350(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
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
          FUN_1801a7350(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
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
          FUN_18019ebc0(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_1801a7140(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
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
          FUN_1801a70f0(param_3,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5));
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
          FUN_18019e530(*(undefined1 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6),param_3);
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
      local_88[0] = 0;
      uVar2 = FUN_180193b80(local_70,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\extension_set.cc"
                            ,0x5bd);
      uVar2 = FUN_180193d70(uVar2,"Non-primitive types can\'t be packed.");
      FUN_180193ca0(local_88,uVar2);
      FUN_180193c40(local_70);
      break;
    case '\r':
      piVar1 = (int *)*param_1;
      if (0 < *piVar1) {
        lVar5 = 8;
        do {
          FUN_18019f4a0(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_18019ebc0(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_1801a70f0(param_3,*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5));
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
          FUN_1801a7140(param_3,*(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + uVar6));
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
          FUN_18019ef90(*(undefined4 *)(*(longlong *)(piVar1 + 2) + lVar5),param_3);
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
          FUN_1801a7350(param_3,lVar5 >> 0x3f ^ lVar5 * 2);
          uVar3 = (int)uVar4 + 1;
          uVar4 = (ulonglong)uVar3;
          piVar1 = (int *)*param_1;
          uVar6 = uVar6 + 8;
        } while ((int)uVar3 < *piVar1);
      }
    }
  }
  return;
}

