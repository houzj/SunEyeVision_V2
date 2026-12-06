// rea decompile_all
// name: CHKR_CommunicationHkrmq::operator=
// address: 0x180001fc0
// body: available
// range: 0x180001fc0-0x18000201f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: class CHKR_CommunicationHkrmq & __ptr64 __cdecl CHKR_CommunicationHkrmq::operator=(class
   CHKR_CommunicationHkrmq const & __ptr64) __ptr64 */

CHKR_CommunicationHkrmq * __thiscall
CHKR_CommunicationHkrmq::operator=(CHKR_CommunicationHkrmq *this,CHKR_CommunicationHkrmq *param_1)

{
  CHKR_CommunicationHkrmq *pCVar1;
  
                    /* 0x1fc0  138  ??4CHKR_CommunicationHkrmq@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  139  ??4CHKR_CommunicationHkrmqPairC@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  140  ??4CHKR_CommunicationHkrmqPairS@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  141  ??4CHKR_CommunicationHkrmqPub@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  142  ??4CHKR_CommunicationHkrmqRep@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  143  ??4CHKR_CommunicationHkrmqReq@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  144  ??4CHKR_CommunicationHkrmqSub@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  154  ??4CHKR_CommunicationPCIEMq@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  155  ??4CHKR_CommunicationPCIEMqPairC@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  156  ??4CHKR_CommunicationPCIEMqPairS@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  157  ??4CHKR_CommunicationPCIEMqPub@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  158  ??4CHKR_CommunicationPCIEMqRep@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  159  ??4CHKR_CommunicationPCIEMqReq@@QEAAAEAV0@AEBV0@@Z
                       0x1fc0  160  ??4CHKR_CommunicationPCIEMqSub@@QEAAAEAV0@AEBV0@@Z */
  pCVar1 = this + 8;
  if (pCVar1 != param_1 + 8) {
    FUN_180003940((longlong *)pCVar1);
    FUN_180004130((longlong *)pCVar1,(longlong *)(param_1 + 8),0);
  }
  *(undefined8 *)(this + 0x18) = *(undefined8 *)(param_1 + 0x18);
  return this;
}

