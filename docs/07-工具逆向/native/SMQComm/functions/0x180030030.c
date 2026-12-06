// rea decompile_all
// name: FUN_180030030
// address: 0x180030030
// body: available
// range: 0x180030030-0x180030284 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4
FUN_180030030(longlong param_1,void *param_2,int *param_3,DWORD param_4,undefined8 *param_5)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  longlong *plVar2;
  int iVar3;
  void *_Src;
  undefined8 uVar4;
  undefined8 uVar5;
  char cVar6;
  DWORD DVar7;
  undefined8 uVar8;
  undefined8 uVar9;
  undefined4 uVar10;
  undefined8 in_stack_ffffffffffffff80;
  undefined4 uVar12;
  undefined8 uVar11;
  undefined4 uStack_4c;
  undefined2 local_48;
  byte bStack_46;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff80 >> 0x20);
  if ((param_2 != (void *)0x0) && (*param_3 != 0)) {
    if (param_4 == 0) {
      param_4 = *(DWORD *)(param_1 + 0x68);
    }
    if ((undefined8 *)(param_1 + 0x28) != (undefined8 *)0x0) {
      DVar7 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x28),param_4);
      if (DVar7 == 0) {
        lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
        }
        lVar1 = **(longlong **)(param_1 + 0x58);
        _Src = *(void **)(lVar1 + 0x20);
        uVar4 = *(undefined8 *)(lVar1 + 0x28);
        iVar3 = (int)uVar4;
        uVar5 = *(undefined8 *)(lVar1 + 0x10);
        uVar9 = *(undefined8 *)(lVar1 + 0x30);
        if (*param_3 < iVar3) {
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(lpCriticalSection);
          }
          uVar10 = 0xc;
        }
        else {
          plVar2 = (longlong *)**(undefined8 **)(param_1 + 0x58);
          *(longlong *)plVar2[1] = *plVar2;
          *(longlong *)(*plVar2 + 8) = plVar2[1];
          *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + -1;
          operator_delete(plVar2);
          if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
            LeaveCriticalSection(lpCriticalSection);
          }
          memcpy(param_2,_Src,(longlong)iVar3);
          cVar6 = FUN_180002bf0(2);
          bStack_46 = (byte)((ulonglong)uVar9 >> 0x10);
          if (cVar6 != '\0') {
            uVar8 = FUN_180002910();
            uVar11 = CONCAT44(uVar12,(uint)bStack_46);
            FUN_180002af0(uVar8,2,"[%s@%d] get data from list package type[%d]",
                          "CMQCommBase::RecvDataSliceMode",0x336,uVar11);
            uVar12 = (undefined4)((ulonglong)uVar11 >> 0x20);
          }
          uVar10 = 0;
          if ((byte)(bStack_46 - 1) < 2) {
            uVar10 = 0xd;
          }
          uVar8 = FUN_180005ca0();
          uStack_4c = (undefined4)((ulonglong)uVar4 >> 0x20);
          FUN_18002d0b0(uVar8,_Src,uStack_4c);
        }
        *param_3 = iVar3;
        *param_5 = uVar5;
        local_48 = (undefined2)uVar9;
        *(undefined2 *)(param_5 + 1) = local_48;
        cVar6 = FUN_180002bf0(2);
        if (cVar6 != '\0') {
          uVar9 = FUN_180002910();
          FUN_180002af0(uVar9,2,"[%s@%d] --------------[%d]","CMQCommBase::RecvDataSliceMode",0x349,
                        CONCAT44(uVar12,uVar10));
        }
        return uVar10;
      }
    }
    return 9;
  }
  cVar6 = FUN_180002bf0(4);
  if (cVar6 != '\0') {
    uVar9 = FUN_180002910();
    FUN_180002af0(uVar9,4,"[%s@%d] pRecvBuf[%p] nRecvBufLen[%d]","CMQCommBase::RecvDataSliceMode",
                  0x322,param_2,*param_3);
  }
  return 2;
}

