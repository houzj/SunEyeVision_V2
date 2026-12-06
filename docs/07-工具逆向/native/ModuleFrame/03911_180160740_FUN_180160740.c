
int FUN_180160740(undefined8 *param_1,undefined4 *param_2,undefined4 *param_3,int param_4,
                 longlong param_5)

{
  byte bVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  byte bVar6;
  int iVar7;
  uint uVar8;
  undefined8 *_Memory;
  void *pvVar9;
  undefined8 uVar10;
  longlong lVar11;
  undefined4 local_res8 [2];
  uint local_38 [2];
  undefined8 local_30;
  byte local_28 [16];
  
  if ((param_1 == (undefined8 *)0x0) || (param_1[0x12] == 0)) {
    return -0x66;
  }
  if (param_1[0x22] != 0) {
    FUN_1801604c0();
  }
  iVar7 = FUN_18015f750(param_1,local_38,&local_30,local_res8);
  if (iVar7 != 0) {
    return -0x67;
  }
  _Memory = malloc(0x120);
  if (_Memory == (undefined8 *)0x0) {
    return -0x68;
  }
  pvVar9 = malloc(0x4000);
  lVar11 = 0;
  _Memory[0xe] = local_30;
  _Memory[0x10] = 0;
  *_Memory = pvVar9;
  *(int *)(_Memory + 0x23) = param_4;
  *(undefined4 *)(_Memory + 0xf) = local_res8[0];
  if (pvVar9 == (void *)0x0) {
    free(_Memory);
LAB_18016081b:
    iVar7 = -0x68;
  }
  else {
    *(undefined4 *)(_Memory + 0xd) = 0;
    if (param_2 != (undefined4 *)0x0) {
      *param_2 = *(undefined4 *)((longlong)param_1 + 0xbc);
    }
    if (param_3 != (undefined4 *)0x0) {
      *param_3 = 6;
      uVar8 = *(uint *)(param_1 + 0x17) & 6;
      if (uVar8 == 2) {
        *param_3 = 9;
      }
      else if (uVar8 == 4) {
        *param_3 = 2;
      }
      else if (uVar8 == 6) {
        *param_3 = 1;
      }
    }
    uVar2 = *(undefined4 *)((longlong)param_1 + 0xc4);
    *(undefined4 *)(_Memory + 0x12) = 0;
    _Memory[0x11] = 0;
    *(undefined4 *)((longlong)_Memory + 0x94) = uVar2;
    *(undefined4 *)(_Memory + 0x21) = *(undefined4 *)((longlong)param_1 + 0xbc);
    _Memory[0x20] = param_1[0xc];
    uVar10 = param_1[1];
    _Memory[0x15] = *param_1;
    _Memory[0x16] = uVar10;
    uVar10 = param_1[3];
    _Memory[0x17] = param_1[2];
    _Memory[0x18] = uVar10;
    uVar10 = param_1[5];
    _Memory[0x19] = param_1[4];
    _Memory[0x1a] = uVar10;
    uVar10 = param_1[7];
    _Memory[0x1b] = param_1[6];
    _Memory[0x1c] = uVar10;
    uVar2 = *(undefined4 *)((longlong)param_1 + 0x44);
    uVar4 = *(undefined4 *)(param_1 + 9);
    uVar5 = *(undefined4 *)((longlong)param_1 + 0x4c);
    *(undefined4 *)(_Memory + 0x1d) = *(undefined4 *)(param_1 + 8);
    *(undefined4 *)((longlong)_Memory + 0xec) = uVar2;
    *(undefined4 *)(_Memory + 0x1e) = uVar4;
    *(undefined4 *)((longlong)_Memory + 0xf4) = uVar5;
    _Memory[0x1f] = param_1[10];
    uVar10 = param_1[0xf];
    *(undefined4 *)((longlong)_Memory + 0x24) = 0;
    _Memory[0x22] = uVar10;
    if ((*(int *)((longlong)param_1 + 0xbc) == 0xc) && (param_4 == 0)) {
      *(undefined4 *)(_Memory + 0x23) = 1;
    }
    else if ((*(int *)((longlong)param_1 + 0xbc) == 8) && (param_4 == 0)) {
      _Memory[7] = 0;
      _Memory[8] = 0;
      _Memory[1] = 0;
      _Memory[9] = 0;
      *(undefined4 *)(_Memory + 2) = 0;
      iVar7 = FUN_180165640(_Memory + 1,0xfffffff1,"1.2.11",0x58);
      if (iVar7 != 0) {
        free(_Memory);
        return iVar7;
      }
      *(undefined4 *)(_Memory + 0xd) = 8;
    }
    _Memory[0x13] = param_1[0x19];
    _Memory[0x14] = param_1[0x1a];
    lVar3 = param_1[0x21];
    *(undefined4 *)(_Memory + 2) = 0;
    _Memory[0xc] = (ulonglong)local_38[0] + 0x1e + lVar3;
    param_1[0x22] = _Memory;
    *(undefined4 *)(param_1 + 0x23) = 0;
    if (param_5 != 0) {
      uVar10 = FUN_1801615a0();
      param_1[0x26] = uVar10;
      FUN_18015df20(param_5,param_1 + 0x24,uVar10);
      iVar7 = FUN_180163bf0(param_1,param_1[0xc],
                            *(longlong *)(param_1[0x22] + 0x110) +
                            *(longlong *)(param_1[0x22] + 0x60),0);
      if ((iVar7 != 0) ||
         (uVar8 = (*(code *)param_1[1])(param_1[7],param_1[0xc],local_28,0xc), uVar8 < 0xc))
      goto LAB_18016081b;
      do {
        uVar10 = param_1[0x26];
        bVar6 = FUN_18015f730(param_1 + 0x24,uVar10);
        bVar1 = local_28[lVar11];
        local_28[lVar11] = bVar6 ^ bVar1;
        FUN_180161210(param_1 + 0x24,uVar10,(int)(char)(bVar6 ^ bVar1));
        lVar11 = lVar11 + 1;
      } while (lVar11 < 0xc);
      *(longlong *)(param_1[0x22] + 0x60) = *(longlong *)(param_1[0x22] + 0x60) + 0xc;
      *(undefined4 *)(param_1 + 0x23) = 1;
    }
    iVar7 = 0;
  }
  return iVar7;
}

