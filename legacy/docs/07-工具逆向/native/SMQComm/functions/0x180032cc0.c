// rea decompile_all
// name: FUN_180032cc0
// address: 0x180032cc0
// body: available
// range: 0x180032cc0-0x180032e8a inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180032cc0(longlong param_1,void *param_2,int *param_3,undefined8 *param_4,
                 undefined2 *param_5)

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
  int iVar10;
  undefined4 uStack_5c;
  undefined2 local_58;
  
  if ((param_2 != (void *)0x0) && (*param_3 != 0)) {
    if ((undefined8 *)(param_1 + 0x28) != (undefined8 *)0x0) {
      DVar7 = WaitForSingleObject(*(HANDLE *)(param_1 + 0x28),*(DWORD *)(param_1 + 0x68));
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
        if (iVar3 < *param_3) {
          iVar10 = 0;
          plVar2 = (longlong *)**(undefined8 **)(param_1 + 0x58);
          *(longlong *)plVar2[1] = *plVar2;
          *(longlong *)(*plVar2 + 8) = plVar2[1];
          *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + -1;
          operator_delete(plVar2);
        }
        else {
          iVar10 = 0xc;
        }
        *param_3 = iVar3;
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(lpCriticalSection);
        }
        if (iVar10 == 0) {
          memcpy(param_2,_Src,(longlong)*param_3);
          uVar8 = FUN_180005ca0();
          uStack_5c = (undefined4)((ulonglong)uVar4 >> 0x20);
          FUN_18002d0b0(uVar8,_Src,uStack_5c);
          *param_4 = uVar5;
          local_58 = (undefined2)uVar9;
          *param_5 = local_58;
        }
        return iVar10;
      }
    }
    return 9;
  }
  cVar6 = FUN_180002bf0(4);
  if (cVar6 != '\0') {
    uVar9 = FUN_180002910();
    FUN_180002af0(uVar9,4,"[%s@%d] pRecvBuf is[%p] nRecvBufLen[%d],socketid[%d]",
                  "CMQCommBaseServer::RecvClientData",0x1c6,param_2,*param_3,*param_4);
  }
  return 2;
}

