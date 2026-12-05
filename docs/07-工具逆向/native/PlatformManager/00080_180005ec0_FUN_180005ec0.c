
int FUN_180005ec0(int *param_1,uint param_2,longlong param_3,uint *param_4)

{
  byte bVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  ulonglong uVar5;
  uint *puVar6;
  int *piVar7;
  uint uVar8;
  uint uVar9;
  uint uVar10;
  byte *pbVar11;
  ulonglong uVar12;
  
  uVar12 = (ulonglong)param_2;
  uVar10 = 1;
  piVar7 = param_1;
  if (1 < param_2) {
    do {
      if (piVar7[0xe] != *piVar7) {
        return 0x10;
      }
      uVar10 = uVar10 + 1;
      piVar7 = piVar7 + 0xe;
    } while (uVar10 < param_2);
  }
  lVar3 = func_0x0001807466ac(1,*param_4);
  if (lVar3 == 0) {
    iVar2 = 0xd;
  }
  else {
    iVar2 = FUN_1800056f4(param_1,uVar12,lVar3,param_4,0xf);
    if (iVar2 == 0) {
      lVar4 = func_0x0001807466ac(uVar12,0x10);
      if (lVar4 == 0) {
        iVar2 = 0xd;
      }
      else {
        uVar5 = lVar3 + 2;
        if (0x7f < *(byte *)(lVar3 + 1)) {
          uVar5 = uVar5 + (*(byte *)(lVar3 + 1) & 0x7f);
        }
        uVar10 = (int)uVar5 - (int)lVar3;
        if (uVar5 < (ulonglong)*param_4 + lVar3) {
          puVar6 = (uint *)(lVar4 + 8);
          do {
            *(ulonglong *)(puVar6 + -2) = uVar5;
            bVar1 = *(byte *)(uVar5 + 1);
            iVar2 = 2;
            if (bVar1 < 0x80) {
              *puVar6 = (uint)bVar1;
            }
            else {
              uVar8 = bVar1 & 0x7f;
              *puVar6 = 0;
              if ((bVar1 & 0x7f) != 0) {
                uVar9 = 0;
                pbVar11 = (byte *)(uVar5 + 2);
                iVar2 = uVar8 + 2;
                do {
                  bVar1 = *pbVar11;
                  pbVar11 = pbVar11 + 1;
                  uVar9 = uVar9 << 8 | (uint)bVar1;
                  uVar8 = uVar8 - 1;
                  *puVar6 = uVar9;
                } while (uVar8 != 0);
              }
            }
            *puVar6 = *puVar6 + iVar2;
            uVar8 = *puVar6;
            puVar6 = puVar6 + 4;
            uVar5 = uVar5 + uVar8;
          } while (uVar5 < (ulonglong)*param_4 + lVar3);
        }
        func_0x0001807466b8(lVar4,uVar12,0x10,FUN_180005e3c);
        FUN_1800182c0(param_3,lVar3,uVar10);
        if (param_2 != 0) {
          piVar7 = (int *)(lVar4 + 8);
          do {
            FUN_1800182c0((ulonglong)uVar10 + param_3,*(undefined8 *)(piVar7 + -2),*piVar7);
            uVar10 = uVar10 + *piVar7;
            piVar7 = piVar7 + 4;
            uVar12 = uVar12 - 1;
          } while (uVar12 != 0);
        }
        func_0x00018074608e(lVar4);
        iVar2 = 0;
      }
    }
    func_0x00018074608e(lVar3);
  }
  return iVar2;
}

