
undefined8 FUN_18014a72c(longlong param_1,longlong param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined4 auStack_28 [2];
  longlong lStack_20;
  undefined4 uStack_18;
  
  uVar1 = *(undefined8 *)(param_1 + 0x10);
  lVar5 = LocalAlloc(0x40);
  if (lVar5 == 0) {
    return 0xffffffff;
  }
  iVar3 = InitializeSecurityDescriptor(lVar5,1);
  if ((iVar3 == 0) || (iVar3 = SetSecurityDescriptorDacl(lVar5,1,0,0), iVar3 == 0)) {
code_r0x00018014a98c:
    LocalFree(lVar5);
  }
  else {
    auStack_28[0] = 0x18;
    uStack_18 = 1;
    lStack_20 = lVar5;
    if (((*(uint *)(param_1 + 0x38) & 0x200) == 0) && (param_2 != 0)) {
      if ((*(uint *)(param_1 + 0x38) & 0x2000000) == 0) {
        *(undefined4 *)(param_1 + 0xf0) = 4;
      }
      lVar6 = func_0x000180746094();
      *(longlong *)(param_1 + 0xf8) = lVar6;
      if (lVar6 == 0) {
        FUN_180149034();
      }
      iVar3 = 0;
      if (0 < *(int *)(param_1 + 0xf0)) {
        lVar6 = 0;
        do {
          lVar2 = *(longlong *)(param_1 + 0xf8);
          iVar3 = iVar3 + 1;
          *(undefined8 *)(lVar6 + 0x20 + lVar2) = 0;
          *(undefined8 *)(lVar6 + 0x50 + lVar2) = 0xffffffffffffffff;
          *(undefined8 *)(lVar6 + 0x58 + lVar2) = 0;
          *(undefined4 *)(lVar6 + 8 + lVar2) = 9;
          *(longlong *)(lVar6 + lVar2) = param_1;
          lVar6 = lVar6 + 0x60;
        } while (iVar3 < *(int *)(param_1 + 0xf0));
      }
      iVar3 = FUN_180152a3c(param_2,0,0);
      lVar6 = func_0x000180746094((longlong)(iVar3 * 2));
      *(longlong *)(param_1 + 0xe8) = lVar6;
      if (lVar6 == 0) {
        FUN_180149034(0xe,&UNK_1807c4840);
      }
      iVar3 = FUN_180152a3c(param_2,*(undefined8 *)(param_1 + 0xe8),
                            (ulonglong)(longlong)(iVar3 * 2) >> 1);
      if (iVar3 != 0) {
        uVar7 = CreateNamedPipeW(*(undefined8 *)(param_1 + 0xe8),0x40080003,0,0xff,0x10000,0x10000,0
                                 ,auStack_28);
        *(undefined8 *)(*(longlong *)(param_1 + 0xf8) + 0x50) = uVar7;
        lVar6 = *(longlong *)(*(longlong *)(param_1 + 0xf8) + 0x50);
        if (lVar6 == -1) {
          iVar3 = GetLastError();
          uVar7 = 5;
          if (iVar3 == 5) {
            iVar3 = 5;
          }
          else {
            uVar7 = 3;
            if ((iVar3 != 3) && (iVar3 != 0x7b)) goto code_r0x00018014a946;
          }
          func_0x000180148488(uVar1,uVar7,iVar3);
        }
        else {
          iVar3 = FUN_18014a32c(uVar1,param_1,lVar6,0);
          if (iVar3 == 0) {
            *(undefined8 *)(param_1 + 0x100) = 0;
            *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x2000200;
            return 0;
          }
          iVar3 = GetLastError();
code_r0x00018014a946:
          FUN_180148494(uVar1,iVar3);
        }
        if (*(longlong *)(param_1 + 0xe8) != 0) {
          func_0x00018074608e();
          *(undefined8 *)(param_1 + 0xe8) = 0;
        }
        if (*(longlong *)(*(longlong *)(param_1 + 0xf8) + 0x50) != -1) {
          CloseHandle();
          *(undefined8 *)(*(longlong *)(param_1 + 0xf8) + 0x50) = 0xffffffffffffffff;
        }
        goto code_r0x00018014a98c;
      }
      uVar4 = GetLastError();
    }
    else {
      uVar4 = 0x2726;
    }
    FUN_180148494(uVar1,uVar4);
  }
  return 0xffffffff;
}

